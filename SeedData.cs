using EmploymentHelpSystem.Helpers;
using EmploymentHelpSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmploymentHelpSystem.Data
{
    public static class SeedData
    {
        public static void Initialize(AppDbContext context)
        {
            context.Database.EnsureCreated();

            // 1. Статусы трудоустройства
            if (!context.EmploymentStatuses.Any())
            {
                context.EmploymentStatuses.AddRange(
                    new EmploymentStatus { Name = "Трудоустроен" },
                    new EmploymentStatus { Name = "В поиске" },
                    new EmploymentStatus { Name = "Продолжает обучение" },
                    new EmploymentStatus { Name = "Служба в армии" }
                );
                context.SaveChanges();
            }

            // 2. Специальности (реальные для техникума)
            if (!context.Specialties.Any())
            {
                context.Specialties.AddRange(
                    new Specialty { Code = "09.02.07", Name = "Информационные системы и программирование", Department = "ИТ" },
                    new Specialty { Code = "15.02.12", Name = "Монтаж, техническое обслуживание и ремонт промышленного оборудования", Department = "Техническое" },
                    new Specialty { Code = "38.02.01", Name = "Экономика и бухгалтерский учет", Department = "Экономический" },
                    new Specialty { Code = "23.02.07", Name = "Техническое обслуживание и ремонт двигателей, систем и агрегатов автомобилей", Department = "Автомобильный" },
                    new Specialty { Code = "43.02.10", Name = "Туризм", Department = "Сервис" },
                    new Specialty { Code = "13.02.11", Name = "Техническая эксплуатация и обслуживание электрического и электромеханического оборудования", Department = "Энергетический" }
                );
                context.SaveChanges();
            }

            // 3. Работодатели (Миасс и Челябинская область)
            if (!context.Employers.Any())
            {
                context.Employers.AddRange(
                    new Employer
                    {
                        CompanyName = "ООО «ИТ-Решения»",
                        ContactPerson = "Иванов Иван Иванович",
                        Phone = "8-351-123-4567",
                        Email = "hr@it-solutions.ru",
                        Website = "it-solutions.ru",
                        Address = "г. Миасс, ул. Ленина, 10",
                        Description = "Разработка программного обеспечения, внедрение ERP-систем"
                    },
                    new Employer
                    {
                        CompanyName = "АО «Автозавод Урал»",
                        ContactPerson = "Петрова Анна Сергеевна",
                        Phone = "8-3513-29-88-77",
                        Email = "hr@uralaz.ru",
                        Website = "uralaz.ru",
                        Address = "г. Миасс, пр. Автозаводцев, 1",
                        Description = "Производство автомобилей Урал, автокомпонентов"
                    },
                    new Employer
                    {
                        CompanyName = "ООО «Тур-Миасс»",
                        ContactPerson = "Сидоров Виктор Петрович",
                        Phone = "8-3513-55-66-77",
                        Email = "info@tur-miass.ru",
                        Website = "tur-miass.ru",
                        Address = "г. Миасс, ул. 8 Марта, 15",
                        Description = "Туристическое агентство, организация путешествий"
                    },
                    new Employer
                    {
                        CompanyName = "МБУ «Центр занятости населения»",
                        ContactPerson = "Кузнецова Ольга Владимировна",
                        Phone = "8-3513-53-12-34",
                        Email = "czn-miass@mail.ru",
                        Website = "trudvsem.ru",
                        Address = "г. Миасс, пр. Октября, 25",
                        Description = "Государственная служба занятости"
                    },
                    new Employer
                    {
                        CompanyName = "ООО «Уралэнергострой»",
                        ContactPerson = "Михайлов Дмитрий Александрович",
                        Phone = "8-3513-22-33-44",
                        Email = "uec@mail.ru",
                        Website = "",
                        Address = "г. Миасс, ул. Гагарина, 5",
                        Description = "Строительство и обслуживание энергообъектов"
                    },
                    new Employer
                    {
                        CompanyName = "ИП Сергеев А.Н.",
                        ContactPerson = "Сергеев Алексей Николаевич",
                        Phone = "8-912-345-67-89",
                        Email = "sergeev@mail.ru",
                        Website = "",
                        Address = "г. Миасс, ул. Калинина, 12",
                        Description = "Розничная торговля автозапчастями"
                    },
                    new Employer
                    {
                        CompanyName = "ООО «Бухгалтерский центр»",
                        ContactPerson = "Смирнова Елена Васильевна",
                        Phone = "8-3513-44-55-66",
                        Email = "buhcenter@mail.ru",
                        Website = "",
                        Address = "г. Миасс, ул. Советская, 8",
                        Description = "Бухгалтерское сопровождение бизнеса"
                    },
                    new Employer
                    {
                        CompanyName = "Гостиница «Уральские зори»",
                        ContactPerson = "Козлова Татьяна Петровна",
                        Phone = "8-3513-66-77-88",
                        Email = "hotel@uralzor.ru",
                        Website = "uralzor.ru",
                        Address = "г. Миасс, ул. Ленина, 123",
                        Description = "Гостиничный бизнес, туризм"
                    }
                );
                context.SaveChanges();
            }

            // 4. Вакансии
            if (!context.Vacancies.Any())
            {
                var employerIt = context.Employers.First(e => e.CompanyName.Contains("ИТ-Решения"));
                var employerAuto = context.Employers.First(e => e.CompanyName.Contains("Автозавод"));
                var employerTur = context.Employers.First(e => e.CompanyName.Contains("Тур-Миасс"));
                var employerCzn = context.Employers.First(e => e.CompanyName.Contains("Центр занятости"));
                var employerEnergy = context.Employers.First(e => e.CompanyName.Contains("Уралэнергострой"));
                var employerAutoParts = context.Employers.First(e => e.CompanyName.Contains("ИП Сергеев"));
                var employerBuh = context.Employers.First(e => e.CompanyName.Contains("Бухгалтерский центр"));
                var employerHotel = context.Employers.First(e => e.CompanyName.Contains("Уральские зори"));

                var specIt = context.Specialties.First(s => s.Code == "09.02.07");
                var specAuto = context.Specialties.First(s => s.Code == "23.02.07");
                var specTur = context.Specialties.First(s => s.Code == "43.02.10");
                var specEnergy = context.Specialties.First(s => s.Code == "13.02.11");
                var specEcon = context.Specialties.First(s => s.Code == "38.02.01");
                var specTech = context.Specialties.First(s => s.Code == "15.02.12");

                context.Vacancies.AddRange(
                    new Vacancy
                    {
                        Title = "Программист C#",
                        EmployerId = employerIt.Id,
                        SpecialtyId = specIt.Id,
                        SalaryMin = 40000,
                        SalaryMax = 70000,
                        Description = "Разработка desktop-приложений, веб-сервисов",
                        Requirements = "Знание C#, WPF, ASP.NET Core, SQL",
                        IsActive = true,
                        PublishedDate = DateTime.Now.AddDays(-10),
                        City = "Миасс"
                    },
                    new Vacancy
                    {
                        Title = "Инженер-конструктор",
                        EmployerId = employerAuto.Id,
                        SpecialtyId = specAuto.Id,
                        SalaryMin = 45000,
                        SalaryMax = 65000,
                        Description = "Проектирование узлов автомобилей, 3D-моделирование",
                        Requirements = "AutoCAD, SolidWorks, чтение чертежей",
                        IsActive = true,
                        PublishedDate = DateTime.Now.AddDays(-5),
                        City = "Миасс"
                    },
                    new Vacancy
                    {
                        Title = "Менеджер по туризму",
                        EmployerId = employerTur.Id,
                        SpecialtyId = specTur.Id,
                        SalaryMin = 30000,
                        SalaryMax = 50000,
                        Description = "Организация туров, работа с клиентами",
                        Requirements = "Знание турпродуктов, английский язык",
                        IsActive = true,
                        PublishedDate = DateTime.Now.AddDays(-15),
                        City = "Миасс"
                    },
                    new Vacancy
                    {
                        Title = "Специалист по работе с молодёжью",
                        EmployerId = employerCzn.Id,
                        SpecialtyId = null,
                        SalaryMin = 25000,
                        SalaryMax = 35000,
                        Description = "Помощь в трудоустройстве молодёжи",
                        Requirements = "Коммуникабельность, знание ПК",
                        IsActive = true,
                        PublishedDate = DateTime.Now.AddDays(-7),
                        City = "Миасс"
                    },
                    new Vacancy
                    {
                        Title = "Электромонтёр",
                        EmployerId = employerEnergy.Id,
                        SpecialtyId = specEnergy.Id,
                        SalaryMin = 35000,
                        SalaryMax = 55000,
                        Description = "Обслуживание электрооборудования",
                        Requirements = "Группа допуска по электробезопасности",
                        IsActive = true,
                        PublishedDate = DateTime.Now.AddDays(-12),
                        City = "Челябинск"
                    },
                    new Vacancy
                    {
                        Title = "Продавец автозапчастей",
                        EmployerId = employerAutoParts.Id,
                        SpecialtyId = specAuto.Id,
                        SalaryMin = 20000,
                        SalaryMax = 40000,
                        Description = "Консультация клиентов, подбор запчастей",
                        Requirements = "Знание автомобилей, опыт работы",
                        IsActive = true,
                        PublishedDate = DateTime.Now.AddDays(-20),
                        City = "Миасс"
                    },
                    new Vacancy
                    {
                        Title = "Бухгалтер",
                        EmployerId = employerBuh.Id,
                        SpecialtyId = specEcon.Id,
                        SalaryMin = 40000,
                        SalaryMax = 60000,
                        Description = "Ведение бухгалтерского учёта",
                        Requirements = "1С: Бухгалтерия, знание НК",
                        IsActive = true,
                        PublishedDate = DateTime.Now.AddDays(-3),
                        City = "Миасс"
                    },
                    new Vacancy
                    {
                        Title = "Администратор гостиницы",
                        EmployerId = employerHotel.Id,
                        SpecialtyId = specTur.Id,
                        SalaryMin = 25000,
                        SalaryMax = 35000,
                        Description = "Приём и размещение гостей, бронирование",
                        Requirements = "Навыки работы с ПК, английский язык",
                        IsActive = true,
                        PublishedDate = DateTime.Now.AddDays(-8),
                        City = "Миасс"
                    },
                    new Vacancy
                    {
                        Title = "Техник-механик",
                        EmployerId = employerAuto.Id,
                        SpecialtyId = specTech.Id,
                        SalaryMin = 35000,
                        SalaryMax = 50000,
                        Description = "Обслуживание промышленного оборудования",
                        Requirements = "Знание механики, электроники",
                        IsActive = true,
                        PublishedDate = DateTime.Now.AddDays(-14),
                        City = "Миасс"
                    },
                    new Vacancy
                    {
                        Title = "Web-разработчик (стажёр)",
                        EmployerId = employerIt.Id,
                        SpecialtyId = specIt.Id,
                        SalaryMin = 20000,
                        SalaryMax = 30000,
                        Description = "Обучение и стажировка по веб-разработке",
                        Requirements = "Базовые знания HTML, CSS, JS",
                        IsActive = true,
                        PublishedDate = DateTime.Now.AddDays(-2),
                        City = "Миасс"
                    }
                );
                context.SaveChanges();
            }

            // 5. Выпускники (30+)
            if (!context.Graduates.Any())
            {
                var specialties = context.Specialties.ToList();
                var statuses = context.EmploymentStatuses.ToList();
                var random = new Random();

                var firstNames = new[] { "Алексей", "Дмитрий", "Иван", "Сергей", "Анна", "Елена", "Мария", "Ольга", "Татьяна", "Кирилл", "Максим", "Артём", "Денис", "Андрей", "Владимир", "Наталья", "Ирина", "Светлана", "Екатерина", "Юлия" };
                var lastNames = new[] { "Иванов", "Петров", "Сидоров", "Кузнецов", "Смирнов", "Попов", "Васильев", "Соколов", "Михайлов", "Новиков", "Фёдоров", "Морозов", "Волков", "Алексеев", "Лебедев", "Козлов", "Егоров", "Павлов", "Семёнов", "Голубев" };
                var middleNames = new[] { "Алексеевич", "Дмитриевич", "Иванович", "Сергеевич", "Андреевич", "Владимирович", "Петрович", "Николаевич", "Александрович", "Михайлович", "Алексеевна", "Дмитриевна", "Ивановна", "Сергеевна", "Андреевна", "Владимировна", "Петровна", "Николаевна", "Александровна", "Михайловна" };

                for (int i = 1; i <= 35; i++)
                {
                    var firstName = firstNames[random.Next(firstNames.Length)];
                    var lastName = lastNames[random.Next(lastNames.Length)];
                    var middleName = middleNames[random.Next(middleNames.Length)];
                    var specialty = specialties[random.Next(specialties.Count)];
                    var status = statuses[random.Next(statuses.Count)];
                    var birthYear = 2000 + random.Next(6);
                    var birthMonth = random.Next(1, 13);
                    var birthDay = random.Next(1, 29);
                    var graduationYear = birthYear + 18 + random.Next(3);
                    var avgScore = Math.Round(3 + random.NextDouble() * 2, 2);
                    var phone = $"+7-{random.Next(900, 999)}-{random.Next(100, 999)}-{random.Next(10, 99)}-{random.Next(10, 99)}";
                    var email = $"{lastName.ToLower()}.{firstName.ToLower()}@mail.ru";

                    context.Graduates.Add(new Graduate
                    {
                        LastName = lastName,
                        FirstName = firstName,
                        MiddleName = middleName,
                        BirthDate = new DateTime(birthYear, birthMonth, birthDay),
                        Phone = phone,
                        Email = email,
                        SpecialtyId = specialty.Id,
                        GraduationYear = graduationYear,
                        AverageScore = avgScore,
                        EmploymentStatusId = status.Id,
                        ResumeText = $"Резюме {lastName} {firstName}\n\nОбразование: {specialty.Name}\nГод окончания: {graduationYear}\nСредний балл: {avgScore}\n\nО себе: ответственный, целеустремлённый."
                    });
                }
                context.SaveChanges();
            }

            // 6. Пользователи
            if (!context.Users.Any())
            {
                context.Users.AddRange(
                    new User { Username = "admin", PasswordHash = HashHelper.HashPassword("admin"), Role = "Admin", FullName = "Администратор системы" },
                    new User { Username = "employee", PasswordHash = HashHelper.HashPassword("employee"), Role = "Employee", FullName = "Сотрудник отдела трудоустройства" },
                    new User { Username = "viewer", PasswordHash = HashHelper.HashPassword("viewer"), Role = "Viewer", FullName = "Наблюдатель" }
                );
                context.SaveChanges();
            }

            // 7. Мероприятия (на текущий год)
            if (!context.Consultations.Any())
            {
                var currentYear = DateTime.Now.Year;
                context.Consultations.AddRange(
                    new Consultation
                    {
                        Title = "Ярмарка вакансий «Старт карьеры»",
                        Description = "Встреча выпускников с работодателями города",
                        EventDate = new DateTime(currentYear, 4, 15, 10, 0, 0),
                        EventType = "Ярмарка вакансий",
                        Location = "Актовый зал ГПОУ МПТ"
                    },
                    new Consultation
                    {
                        Title = "Мастер-класс по составлению резюме",
                        Description = "Практические советы по созданию эффективного резюме",
                        EventDate = new DateTime(currentYear, 3, 10, 14, 0, 0),
                        EventType = "Мастер-класс",
                        Location = "Кабинет 210"
                    },
                    new Consultation
                    {
                        Title = "Тренинг «Успешное собеседование»",
                        Description = "Психологический тренинг с элементами ролевых игр",
                        EventDate = new DateTime(currentYear, 5, 20, 15, 0, 0),
                        EventType = "Тренинг",
                        Location = "Кабинет психолога"
                    },
                    new Consultation
                    {
                        Title = "Консультация по трудоустройству",
                        Description = "Индивидуальные консультации для выпускников",
                        EventDate = new DateTime(currentYear, 2, 5, 10, 0, 0),
                        EventType = "Консультация",
                        Location = "Отдел трудоустройства"
                    },
                    new Consultation
                    {
                        Title = "Встреча с представителями АО «Автозавод Урал»",
                        Description = "Презентация вакансий и экскурсия на предприятие",
                        EventDate = new DateTime(currentYear, 6, 10, 9, 0, 0),
                        EventType = "Ярмарка вакансий",
                        Location = "АО «Автозавод Урал»"
                    },
                    new Consultation
                    {
                        Title = "Вебинар «Самозанятость как альтернатива»",
                        Description = "Онлайн-семинар о возможностях самозанятости",
                        EventDate = new DateTime(currentYear, 9, 12, 11, 0, 0),
                        EventType = "Консультация",
                        Location = "Онлайн (Zoom)"
                    },
                    new Consultation
                    {
                        Title = "Мастер-класс по 1С: Бухгалтерия",
                        Description = "Практическое занятие для будущих бухгалтеров",
                        EventDate = new DateTime(currentYear, 10, 5, 14, 0, 0),
                        EventType = "Мастер-класс",
                        Location = "Компьютерный класс №3"
                    }
                );
                context.SaveChanges();
            }

            // 8. Записи о трудоустройстве (несколько примеров)
            if (!context.EmploymentRecords.Any())
            {
                var graduate = context.Graduates.FirstOrDefault(g => g.EmploymentStatus.Name == "Трудоустроен");
                var employer = context.Employers.FirstOrDefault(e => e.CompanyName.Contains("ИТ-Решения"));
                var vacancy = context.Vacancies.FirstOrDefault(v => v.Title.Contains("Программист"));

                if (graduate != null && employer != null && vacancy != null)
                {
                    context.EmploymentRecords.Add(new EmploymentRecord
                    {
                        GraduateId = graduate.Id,
                        EmployerId = employer.Id,
                        VacancyId = vacancy.Id,
                        EmploymentDate = new DateTime(2024, 9, 1),
                        Position = "Младший программист",
                        Notes = "Работает удалённо"
                    });
                    context.SaveChanges();
                }
            }
        }
    }
}