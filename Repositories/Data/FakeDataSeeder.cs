using MedMapTr.Entities.Models;
using Microsoft.EntityFrameworkCore;

namespace MedMapTr.Repositories.Data;

public static class FakeDataSeeder
{
    public static void Seed(MedMapDbContext context)
    {
        if (!context.Cities.Any())
        {
            SeedInitialData(context);
        }
        else
        {
            EnsureAssignmentsForExistingData(context);
        }
    }

    private static void SeedInitialData(MedMapDbContext context)
    {
        var istanbul = AddCity(context, "Istanbul");

        var kadikoy = AddDistrict(context, "Kadikoy", istanbul.Id);
        var besiktas = AddDistrict(context, "Besiktas", istanbul.Id);
        var istanbulGeneral = AddDistrict(context, "Istanbul Genel", istanbul.Id);

        var departmentData = BuildDepartmentData();

        var subByCode = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        var deptIndex = 1;

        foreach (var entry in departmentData)
        {
            var departmentCode = $"DEP{deptIndex:00}";
            var department = AddDepartment(context, entry.Key, departmentCode);
            deptIndex++;

            foreach (var sub in entry.Value)
            {
                var subDepartment = AddSubDepartment(context, sub.Name, sub.Code, department.Id);
                subByCode[sub.Code] = subDepartment.Id;
            }
        }

        List<int> SubIds(params string[] codes) =>
            codes.Where(code => subByCode.ContainsKey(code)).Select(code => subByCode[code]).Distinct().ToList();

        var generalHospital = AddHospital(context, new Hospital
        {
            Name = "Istanbul Egitim ve Arastirma",
            Lat = 40.9905,
            Lon = 29.0235,
            DistrictId = kadikoy.Id,
            Type = HospitalType.TrainingAndResearch,
            Phone = "+90 212 000 00 00"
        }, SubIds("ACIL", "TRAVMA", "YB_YET", "KARD", "GENCER", "MR", "BT", "PCR", "KANBANK"));

        var acibadem = AddHospital(context, new Hospital
        {
            Name = "Acibadem Kadikoy",
            Lat = 40.9880,
            Lon = 29.0450,
            DistrictId = kadikoy.Id,
            Type = HospitalType.Private,
            Phone = "+90 216 000 00 01"
        }, SubIds("ACIL", "KARD", "MR", "MAMO", "RAD", "USG", "PCR", "PERIN", "KAD"));

        var florence = AddHospital(context, new Hospital
        {
            Name = "Florence Nightingale Besiktas",
            Lat = 41.0445,
            Lon = 29.0092,
            DistrictId = besiktas.Id,
            Type = HospitalType.Private,
            Phone = "+90 212 000 00 02"
        }, SubIds("ACIL", "TRAVMA", "YB_KOR", "KVC", "MR", "BT", "RONTGEN", "ANEST"));

        AddOccupancies(context, generalHospital.Id, subByCode, new Dictionary<string, double>
        {
            ["ACIL"] = 0.82,
            ["TRAVMA"] = 0.78,
            ["YB_YET"] = 0.76,
            ["KARD"] = 0.70,
            ["GENCER"] = 0.65,
            ["MR"] = 0.68,
            ["BT"] = 0.66,
            ["PCR"] = 0.60,
            ["KANBANK"] = 0.55
        });

        AddOccupancies(context, acibadem.Id, subByCode, new Dictionary<string, double>
        {
            ["ACIL"] = 0.65,
            ["KARD"] = 0.58,
            ["MR"] = 0.55,
            ["MAMO"] = 0.50,
            ["RAD"] = 0.60,
            ["USG"] = 0.52,
            ["PCR"] = 0.48,
            ["PERIN"] = 0.50,
            ["KAD"] = 0.54
        });

        AddOccupancies(context, florence.Id, subByCode, new Dictionary<string, double>
        {
            ["ACIL"] = 0.72,
            ["TRAVMA"] = 0.75,
            ["YB_KOR"] = 0.70,
            ["KVC"] = 0.65,
            ["MR"] = 0.78,
            ["BT"] = 0.70,
            ["RONTGEN"] = 0.62,
            ["ANEST"] = 0.64
        });

        var rng = Random.Shared;
        var hospitalTypes = Enum.GetValues<HospitalType>();

        foreach (var seed in BuildHospitalSeeds())
        {
            if (seed.Lat == 0 || seed.Lon == 0)
            {
                continue;
            }

            AddHospital(context, new Hospital
            {
                Name = seed.Name,
                Lat = seed.Lat,
                Lon = seed.Lon,
                DistrictId = istanbulGeneral.Id,
                Type = hospitalTypes[rng.Next(hospitalTypes.Length)],
                Phone = null
            });
        }

        AssignRandomDepartmentsAndOccupancies(context, subByCode);

        context.SaveChanges();
    }

    private static void EnsureAssignmentsForExistingData(MedMapDbContext context)
    {
        var subByCode = context.SubDepartments
            .ToDictionary(s => s.Code, s => s.Id, StringComparer.OrdinalIgnoreCase);

        AssignRandomDepartmentsAndOccupancies(context, subByCode);
        context.SaveChanges();
    }

    private static void AssignRandomDepartmentsAndOccupancies(
        MedMapDbContext context,
        IReadOnlyDictionary<string, int> subByCode)
    {
        if (subByCode.Count == 0 || !context.Hospitals.Any())
        {
            return;
        }

        var subIds = subByCode.Values.ToList();
        var rng = new Random();
        const int maxPerHospital = 40;
        int maxPick = Math.Min(maxPerHospital, subIds.Count);

        var hospitals = context.Hospitals.ToList();
        var occupancyPairs = context.Occupancies
            .AsNoTracking()
            .Select(o => new { o.HospitalId, o.SubDepartmentId })
            .ToList()
            .Select(x => (x.HospitalId, x.SubDepartmentId))
            .ToHashSet();

        foreach (var hospital in hospitals)
        {
            var existingSubs = context.HospitalSubDepartments
                .AsNoTracking()
                .Where(x => x.HospitalId == hospital.Id)
                .Select(x => x.SubDepartmentId)
                .ToList();

            var occupancySubs = context.Occupancies
                .AsNoTracking()
                .Where(o => o.HospitalId == hospital.Id)
                .Select(o => o.SubDepartmentId)
                .Distinct()
                .ToList();

            existingSubs = existingSubs
                .Union(occupancySubs)
                .ToList();

            var invalidSubs = existingSubs.Except(subIds).ToList();
            if (invalidSubs.Any())
            {
                existingSubs = existingSubs.Intersect(subIds).ToList();

                foreach (var invalidSubId in invalidSubs)
                {
                    context.HospitalSubDepartments.Remove(new HospitalSubDepartment
                    {
                        HospitalId = hospital.Id,
                        SubDepartmentId = invalidSubId
                    });
                }
            }

            var remainingSlots = Math.Max(0, maxPerHospital - existingSubs.Count);
            var pickCount = Math.Min(remainingSlots, rng.Next(12, maxPick + 1));
            var randomSubs = subIds
                .OrderBy(_ => rng.Next())
                .Where(id => !existingSubs.Contains(id))
                .Take(pickCount)
                .ToList();

            var desiredSubs = existingSubs
                .Union(randomSubs)
                .Distinct()
                .Take(maxPerHospital)
                .ToList();

            var currentAssignedSubs = context.HospitalSubDepartments
                .AsNoTracking()
                .Where(x => x.HospitalId == hospital.Id)
                .Select(x => x.SubDepartmentId)
                .ToHashSet();

            var toAdd = desiredSubs.Except(currentAssignedSubs).ToList();
            foreach (var subId in toAdd)
            {
                context.HospitalSubDepartments.Add(new HospitalSubDepartment
                {
                    HospitalId = hospital.Id,
                    SubDepartmentId = subId
                });
            }

            foreach (var subId in desiredSubs)
            {
                if (occupancyPairs.Contains((hospital.Id, subId)))
                {
                    continue;
                }

                var occupancy = Math.Clamp(0.6 + rng.NextDouble() * 0.35, 0, 1);
                AddOccupancy(context, hospital.Id, subId, occupancy);
                occupancyPairs.Add((hospital.Id, subId));
            }
        }
    }

    private static Dictionary<string, List<(string Code, string Name)>> BuildDepartmentData() => new()
    {
        ["Acil ve Kritik Bakim"] = new()
        {
            ("ACIL", "Acil Servis"),
            ("YB_YET", "Yogun Bakim (Yetiskin)"),
            ("YB_PED", "Yogun Bakim (Pediatrik)"),
            ("YB_KOR", "Koroner Yogun Bakim"),
            ("TRAVMA", "Travma Merkezi"),
            ("AMBULANS", "Ambulans ve Acil Mudahale")
        },
        ["Dahili Tip Branslari"] = new()
        {
            ("DAH", "Dahiliye (Ic Hastaliklari)"),
            ("KARD", "Kardiyoloji"),
            ("NEF", "Nefroloji"),
            ("END", "Endokrinoloji"),
            ("HEM", "Hematoloji"),
            ("GASTRO", "Gastroenteroloji"),
            ("ONK", "Tibbi Onkoloji"),
            ("ROM", "Romatoloji"),
            ("GERI", "Geriatri"),
            ("INFEK", "Enfeksiyon Hastaliklari"),
            ("GOGUS", "Gogus Hastaliklari"),
            ("FTR", "Fizik Tedavi ve Rehabilitasyon"),
            ("DERM", "Dermatoloji (Cildiye)"),
            ("PSIK", "Psikiyatri"),
            ("AHEK", "Aile Hekimligi"),
            ("ALGO", "Algoloji (Agri)"),
            ("SPOR", "Spor Hekimligi"),
            ("DIET", "Beslenme ve Diyetetik")
        },
        ["Cerrahi Branslar"] = new()
        {
            ("GENCER", "Genel Cerrahi"),
            ("KVC", "Kalp ve Damar Cerrahisi"),
            ("BEYIN", "Beyin ve Sinir Cerrahisi"),
            ("ORT", "Ortopedi ve Travmatoloji"),
            ("GCER", "Gogus Cerrahisi"),
            ("PLASTIK", "Plastik ve Estetik Cerrahi"),
            ("COCCER", "Cocuk Cerrahisi"),
            ("URO", "Uroloji"),
            ("YANIK", "Yanik Unitesi"),
            ("ANEST", "Anestezi ve Reanimasyon")
        },
        ["Kadin, Dogum ve Cocuk"] = new()
        {
            ("KAD", "Kadin Hastaliklari ve Dogum"),
            ("PERIN", "Perinatoloji"),
            ("COC", "Cocuk Sagligi ve Hastaliklari"),
            ("COKARD", "Cocuk Kardiyolojisi"),
            ("CONEF", "Cocuk Nefrolojisi"),
            ("COEND", "Cocuk Endokrinolojisi"),
            ("COHEM", "Cocuk Hematolojisi"),
            ("COGASTRO", "Cocuk Gastroenterolojisi"),
            ("COONK", "Cocuk Onkolojisi"),
            ("YB_YENI", "Yenido§an Yogun Bakim")
        },
        ["Goz ve KBB"] = new()
        {
            ("GOZ", "Goz Hastaliklari"),
            ("KBB", "Kulak-Burun-Bogaz Hastaliklari"),
            ("ODYO", "Odyoloji"),
            ("BASBOY", "Bas ve Boyun Cerrahisi"),
            ("ALERJI", "Alerji ve Immunoloji (Eriskin)"),
            ("COALERJI", "Cocuk Alerji")
        },
        ["Noroloji ve Sinir Sistemi"] = new()
        {
            ("NRO", "Noroloji"),
            ("EPILEPSI", "Epilepsi Merkezi"),
            ("INME", "Inme Merkezi"),
            ("UYKU", "Uyku Laboratuvari"),
            ("NEUROFIZ", "Klinik Norofizyoloji")
        },
        ["Radyoloji ve Goruntuleme"] = new()
        {
            ("RAD", "Radyoloji"),
            ("GIRRAD", "Girisimsal Radyoloji"),
            ("NUKLEER", "Nukleer Tip"),
            ("USG", "Ultrasonografi"),
            ("MR", "MR (Manyetik Rezonans)"),
            ("BT", "Bilgisayarli Tomografi"),
            ("MAMO", "Mamografi"),
            ("RONTGEN", "Rontgen")
        },
        ["Laboratuvar Birimleri"] = new()
        {
            ("BIYO", "Biyokimya"),
            ("MIKRO", "Mikrobiyoloji"),
            ("PATO", "Patoloji"),
            ("GENETIK", "Genetik Tani Merkezi"),
            ("KANBANK", "Kan Bankasi"),
            ("PCR", "PCR Laboratuvari")
        },
        ["Dis ve Agiz Sagligi"] = new()
        {
            ("DIS", "Agiz ve Dis Sagligi"),
            ("ORTO", "Ortodonti"),
            ("PEDODONTI", "Pedodonti (Cocuk Dis)"),
            ("PERIO", "Periodontoloji"),
            ("ENDO", "Endodonti"),
            ("CENE", "Agiz ve Cene Cerrahisi")
        },
        ["Destek ve Ek Hizmetler"] = new()
        {
            ("PALYA", "Palyatif Bakim"),
            ("DIYALIZ", "Diyaliz Merkezi"),
            ("REHAB", "Rehabilitasyon Merkezi"),
            ("PSIKOLOJI", "Psikoloji"),
            ("ERGOTERAPI", "Ergoterapi"),
            ("SOSYAL", "Sosyal Hizmet Birimi"),
            ("ECZANE", "Eczane Hizmetleri"),
            ("SERUM", "Enjeksiyon/Serum Odasi")
        }
    };

    private static IEnumerable<(string Name, double Lat, double Lon)> BuildHospitalSeeds() => new (string, double, double)[]
    {
        ("Arnavutkoy Devlet Hastanesi", 41.1775352, 28.7469795),
        ("Avcilar Murat Koluk Devlet Hastanesi", 40.9847419, 28.7312811),
        ("Basaksehir Devlet Hastanesi", 41.1183732, 28.8084886),
        ("Bahcelievler Devlet Hastanesi", 41.0062353, 28.8443619),
        ("Bayrampasa Devlet Hastanesi", 41.0420279, 28.9022447),
        ("Beykoz Devlet Hastanesi", 41.117618, 29.097243),
        ("Buyukcekmece Mimar Sinan Devlet Hastanesi", 41.0171301, 28.5556012),
        ("Catalca Ilyas Cokay Devlet Hastanesi", 41.1355187, 28.4667495),
        ("Esenyurt Necmi Kadioglu Devlet Hastanesi", 41.0290095, 28.6681551),
        ("Eyupsultan Devlet Hastanesi", 41.0573796, 28.9408284),
        ("Istinye Devlet Hastanesi", 41.1150451, 29.0557033),
        ("Maltepe Devlet Hastanesi", 41.0298988, 28.9141818),
        ("Pendik Devlet Hastanesi", 40.8770125, 29.2294261),
        ("Tuzla Devlet Hastanesi", 40.84433, 29.3021),
        ("Silivri Devlet Hastanesi", 41.0779342, 28.2500895),
        ("Esenler Kadin Dogum ve Cocuk Hastaliklari Hastanesi", 41.055978, 28.869111),
        ("Sultanbeyli Devlet Hastanesi", 40.987557, 29.28273),
        ("Sile Devlet Hastanesi", 41.1621987, 29.5724577),
        ("Uskudar Devlet Hastanesi", 41.0158868, 29.0389735),
        ("Yakacik Dogum ve Cocuk Hastaliklari Hastanesi", 40.9175474, 29.2188895),
        ("Marmara Universitesi Pendik Egitim ve Arastirma Hastanesi", 40.8867734, 29.2631544),
        ("Basaksehir Cam ve Sakura Sehir Hastanesi", 41.105015, 28.7764211),
        ("Prof. Dr. Cemil Tascioglu Sehir Hastanesi", 41.062698, 28.97469),
        ("Istanbul Meslek Hastaliklari Hastanesi", 40.948993, 29.138764),
        ("Erenkoy Fizik Tedavi ve Rehabilitasyon Hastanesi", 40.9748415, 29.0836838),
        ("Sancaktepe Prof. Dr. Feriha Oz Acil Durum Hastanesi", 41.0001246, 29.2095992),
        ("Yesilkoy Prof. Dr. Murat Dilmener Acil Durum Hastanesi", 40.9704213, 28.8081309),
        ("Ahmet Yuksel Oztemre Agiz ve Dis Sagligi Merkezi", 41.0524235, 29.0684837),
        ("Atasehir Agiz ve Dis Sagligi Merkezi", 40.9664776, 29.1053972),
        ("Bagcilar Agiz ve Dis Sagligi Merkezi", 41.0504841, 28.8420959),
        ("Cekmekoy Agiz ve Dis Sagligi Merkezi", 41.020237, 29.2326101),
        ("Goztepe Agiz ve Dis Sagligi Merkezi", 40.9855796, 29.0653497),
        ("Gungoren Agiz ve Dis Sagligi Merkezi", 41.0215791, 28.8710448),
        ("Kucukcekmece Agiz ve Dis Sagligi Merkezi", 41.0217871, 28.7904081),
        ("Kartal Agiz ve Dis Sagligi Merkezi", 40.9120813, 29.2013367),
        ("Sancaktepe Agiz ve Dis Sagligi Merkezi", 40.9823557, 29.2207317),
        ("Sultanbeyli Agiz ve Dis Sagligi Merkezi", 40.9816467, 29.2615068),
        ("Koc Universitesi Hastanesi", 41.0240712, 28.9167833),
        ("Yeditepe Universitesi Kozyatagi Hastanesi", 40.9689548, 29.1035219),
        ("Academic Hospital", 41.0196907, 29.0350839),
        ("Aile Hastanesi", 40.9975621, 28.8669815),
        ("Acibadem Hastanesi Bakirkoy", 40.977644, 28.8729703),
        ("Acibadem Hastanesi Fulya", 41.0557195, 28.9995499),
        ("Acibadem Hastanesi Kadikoy", 41.007126, 29.0431137),
        ("Acibadem Hastanesi Kozyatagi", 40.9766824, 29.0930734),
        ("Acibadem Hastanesi Maslak", 41.1273664, 29.0251987),
        ("Acibadem International Hospital", 40.9588677, 28.8355272),
        ("Aksoy Hastanesi Sisli", 41.0673508, 29.0013661),
        ("Anadolu Hastanesi Uskudar", 41.0214296, 29.0158947),
        ("Avcilar Anadolu Hastanesi", 41.0054462, 28.7061163),
        ("Avicenna Hastanesi Esenler", 41.0408465, 28.881012),
        ("Avicenna Hastanesi Atasehir", 40.9793026, 29.108622),
        ("Avrasya Hospital Zeytinburnu", 41.0032473, 28.9066694),
        ("Avrupa Cerrahi Bakirkoy", 40.9840766, 28.8727471),
        ("Ozel Bagcilar Hastanesi", 41.0479666, 28.8449942),
        ("Bahat Hospital Sultangazi", 41.1061142, 28.8603228),
        ("Balikli Rum Hastanesi", 40.9996039, 28.9175398),
        ("Bayindir Hastanesi Uskudar", 40.9670174, 29.1105662),
        ("Birinci Hastanesi Beylikduzu", 41.011215, 28.6428478),
        ("Bilge Hastanesi Gaziosmanpasa", 41.0695422, 28.9073845),
        ("Central Hospital Kozyatagi", 40.9659307, 29.1003003),
        ("Caginer Hastanesi Kadikoy", 40.9962013, 29.0451871),
        ("Camlik Hastanesi", 40.9893957, 28.8700881),
        ("Capa Hastanesi", 41.0169603, 28.9338819),
        ("Capa Millet Hastanesi", 41.0169603, 28.9338819),
        ("Cevre Hastanesi Mecidiyekoy", 41.0672214, 29.0013232),
        ("Dogan Hastanesi Kucukcekmece", 40.9868908, 28.7838474),
        ("Dragos Hastanesi", 40.9100755, 29.1379553),
        ("Erdem Hastanesi Umraniye", 41.0216471, 29.1197425),
        ("Fatih Hastanesi", 40.9711141, 29.1050971),
        ("Fatih Tip Merkezi", 41.0132094, 29.1909037),
        ("Ozel Gaziosmanpasa Hastanesi", 41.0797533, 28.9066811),
        ("Halkali Kent Hastanesi", 41.0352651, 28.7941886),
        ("Hospitalist Hastanesi", 41.0345832, 28.8550884),
        ("Hisar Intercontinental Hospital Umraniye", 41.0266323, 29.1153162),
        ("Hisar Hospital Camlica", 41.0167865, 29.0943739),
        ("Hizmet Hastanesi Bahcelievler", 41.0010529, 28.8802583),
        ("Kolan Hastanesi Beylikduzu", 41.0065645, 28.6295984),
        ("Lape Hastanesi Sisli", 41.0619819, 28.9905862),
        ("Levent Hastanesi", 41.0901366, 29.0051335),
        ("Lifemed Tip Merkezi Kadikoy", 40.974646, 29.0546275),
        ("Liv Hospital Ulus", 41.0608889, 29.028479),
        ("Marmara Hastanesi Maltepe", 40.9505562, 29.1380383),
        ("Medicana Bahcelievler Hastanesi", 41.0067635, 28.869855),
        ("Medicine Hospital Bagcilar", 41.0303292, 28.8385201),
        ("Medipol Hastanesi Bahcelievler", 40.8845398, 29.2351338),
        ("Medipol Hastanesi Sefakoy", 41.0148037, 28.7983334),
        ("Medipol Hastanesi Pendik", 40.8845398, 29.2351338),
        ("Medipol Hastanesi Camlica", 41.023424, 29.082019),
        ("Medistate Hastanesi", 41.0940587, 29.1000425),
        ("Memorial Hastanesi Sisli", 41.0616496, 28.9726951),
        ("Nisa Hastanesi Yenibosna", 40.9994313, 28.8302352),
        ("NPISTANBUL Beyin Hastanesi Umraniye", 41.0293323, 29.1142649),
        ("Ozel Okmeydani Hastanesi", 41.0525737, 28.96016),
        ("Ozel Akgun Tem Hastanesi", 41.0614165, 28.8016254),
        ("Ozel Avusturya Sen Jorj Hastanesi", 41.0242924, 28.9743145),
        ("Ozel Capa Hastanesi", 41.0133223, 28.9341762),
        ("Ozel Goztepe Hastanesi", 40.9877575, 29.0619965),
        ("Ozel Gungoren Hastanesi", 41.0270178, 28.8717394),
        ("Ozel Kurtkoy Tip Merkezi", 40.9142866, 29.3001219),
        ("Ozel Pendik Bolge Hastanesi", 40.882883, 29.2457095),
        ("Saygi Hastanesi", 40.9697567, 29.2581715),
        ("Surp Pirgic Ermeni Hastanesi", 40.9939323, 28.9146943),
        ("Safak Hastanesi Gaziosmanpasa", 41.0596967, 28.9123842),
        ("Uskudar Hastanesi", 41.0158868, 29.0389735),
        ("Yasar Hastanesi Bakirkoy", 40.9837642, 28.8728374),
        ("Asya Hastanesi Gaziosmanpasa", 41.073873, 28.9038241),
        ("Ozel Basari Hastanesi Gaziosmanpasa", 41.0797982, 28.9066779),
        ("Beylikduzu Devlet Hastanesi", 41.0148047, 28.624511)
    };

    private static void AddOccupancies(MedMapDbContext context, int hospitalId, IReadOnlyDictionary<string, int> subByCode, Dictionary<string, double> occupancyByCode)
    {
        foreach (var entry in occupancyByCode)
        {
            if (subByCode.TryGetValue(entry.Key, out var subId))
            {
                AddOccupancy(context, hospitalId, subId, entry.Value);
            }
        }
    }

    private static City AddCity(MedMapDbContext context, string name)
    {
        var city = new City { Name = name };
        context.Cities.Add(city);
        context.SaveChanges();
        return city;
    }

    private static District AddDistrict(MedMapDbContext context, string name, int cityId)
    {
        var district = new District { Name = name, CityId = cityId };
        context.Districts.Add(district);
        context.SaveChanges();
        return district;
    }

    private static Department AddDepartment(MedMapDbContext context, string name, string code)
    {
        var department = new Department { Name = name, Code = code };
        context.Departments.Add(department);
        context.SaveChanges();
        return department;
    }

    private static SubDepartment AddSubDepartment(MedMapDbContext context, string name, string code, int mainDepartmentId)
    {
        var subDepartment = new SubDepartment { Name = name, Code = code, MainDepartmentId = mainDepartmentId };
        context.SubDepartments.Add(subDepartment);
        context.SaveChanges();
        return subDepartment;
    }

    private static Hospital AddHospital(MedMapDbContext context, Hospital hospital)
    {
        context.Hospitals.Add(hospital);
        context.SaveChanges();
        return hospital;
    }

    private static Hospital AddHospital(MedMapDbContext context, Hospital hospital, IEnumerable<int> subDepartmentIds)
    {
        context.Hospitals.Add(hospital);
        context.SaveChanges();

        foreach (var subId in subDepartmentIds.Distinct().Take(40))
        {
            context.HospitalSubDepartments.Add(new HospitalSubDepartment
            {
                HospitalId = hospital.Id,
                SubDepartmentId = subId
            });
        }

        context.SaveChanges();
        return hospital;
    }

    private static void AddOccupancy(MedMapDbContext context, int hospitalId, int subDepartmentId, double occupancy)
    {
        var record = new OccupancyRecord
        {
            HospitalId = hospitalId,
            SubDepartmentId = subDepartmentId,
            OccupancyRate = Math.Clamp(occupancy, 0, 1)
        };
        context.Occupancies.Add(record);
        context.SaveChanges();
    }
}
