using System;
using System.Collections.Generic;

namespace Kampus
{
    // Starting information for Karabük University (KBÜ), taken from public sources:
    //   karabuk.edu.tr and its department sites (faculty names, switchboard 444 0 478, address),
    //   kutuphane.karabuk.edu.tr (library), sks.karabuk.edu.tr (cafeteria and meal bursary),
    //   oidb.karabuk.edu.tr (cafeteria card and IBAN), kbusanaltur.karabuk.edu.tr (virtual tour),
    //   the official 2-week sample cafeteria menu in the cafeteria tender specification.
    // Check everything against the official sites before publishing.
    public static class KbuData
    {
        public static readonly string[] Faculties =
        {
            "Mühendislik ve Doğa Bilimleri Fakültesi",
            "Tıp Fakültesi",
            "Sağlık Bilimleri Fakültesi",
            "Diş Hekimliği Fakültesi",
            "Bilgisayar ve Bilişim Bilimleri Fakültesi",
            "Edebiyat Fakültesi",
            "İktisadi ve İdari Bilimler Fakültesi",
            "Eğitim Fakültesi",
            "Tasarım Fakültesi",
            "Teknoloji Fakültesi",
            "Safranbolu Turizm Fakültesi",
            "Safranbolu Başak Cengiz Mimarlık Fakültesi",
            "Other"
        };

        public static readonly string[] PostDepartments = AllDepartments();

        private static string[] AllDepartments()
        {
            List<string> list = new List<string> { "All departments" };
            list.AddRange(Faculties);
            return list.ToArray();
        }

        public static readonly string[] PostCategories =
        {
            "Question", "Help wanted", "Discussion", "Announcement"
        };

        public static readonly string[] ProblemCategories =
        {
            "Account", "Cafeteria", "Library", "Transport", "Academic", "Housing", "General"
        };

        public static readonly string[] EventCategories =
        {
            "Academic", "Social", "Sports", "Career", "Culture", "Other"
        };

        public static readonly string[] BuildingCategories =
        {
            "Academic", "Administration", "Health", "Library", "Services", "Sports", "Campus"
        };

        public static readonly InfoItem[] Contacts =
        {
            new InfoItem { Title = "University switchboard", Body = "Main phone line of Karabük University: 444 0 478", LinkText = "Website", Url = "https://www.karabuk.edu.tr" },
            new InfoItem { Title = "Campus address", Body = "Kılavuzlar Mahallesi, Merkez Karabük. The main campus is the Demir Çelik Kampüsü.", LinkText = "Show on map", Url = "https://www.google.com/maps/search/?api=1&query=Karabük+Üniversitesi" },
            new InfoItem { Title = "Library and documentation", Body = "Central library and branch libraries. Check the working hours on the library website before you go.", LinkText = "Library website", Url = "https://kutuphane.karabuk.edu.tr" },
            new InfoItem { Title = "Cafeteria and meal bursary", Body = "The Health, Culture and Sports Department runs the cafeteria and the meal bursary form.", LinkText = "SKS website", Url = "https://sks.karabuk.edu.tr" },
            new InfoItem { Title = "Cafeteria card", Body = "Open a Yapı Kredi account and add your IBAN in the student information system (OBS) to use the cafeteria.", LinkText = "", Url = "" },
            new InfoItem { Title = "Virtual campus tour", Body = "A 360-degree tour of the campus.", LinkText = "Open tour", Url = "https://kbusanaltur.karabuk.edu.tr/" },
            new InfoItem { Title = "Emergency", Body = "In an emergency call 112.", LinkText = "", Url = "" }
        };

        public static List<Building> Buildings()
        {
            return new List<Building>
            {
                new Building { Name = "Rectorate (Rektörlük)", Category = "Administration", Description = "Main administration of the university, on the Demir Çelik campus.", MapQuery = "Karabük Üniversitesi Rektörlük" },
                new Building { Name = "University Square (Üniversite Meydanı)", Category = "Campus", Description = "The square between the Rectorate and the faculty buildings, just after the entrance bridge.", MapQuery = "Karabük Üniversitesi Meydan" },
                new Building { Name = "Faculty of Engineering and Natural Sciences", Category = "Academic", Description = "Kılavuzlar Mahallesi, 413. Sokak, Merkez Karabük.", MapQuery = "Karabük Üniversitesi Mühendislik ve Doğa Bilimleri Fakültesi" },
                new Building { Name = "Social Facilities and Student Life Center", Category = "Services", Description = "Houses the central cafeteria (yemekhane).", MapQuery = "Karabük Üniversitesi Sosyal Tesis ve Öğrenci Yaşam Merkezi" },
                new Building { Name = "Central Library (Merkez Kütüphane)", Category = "Library", Description = "The central library of the university.", MapQuery = "Karabük Üniversitesi Merkez Kütüphane" },
                new Building { Name = "Faculty of Medicine", Category = "Health", Description = "Medical faculty and its hospital.", MapQuery = "Karabük Üniversitesi Tıp Fakültesi" },
                new Building { Name = "Faculty of Dentistry", Category = "Health", Description = "Dentistry faculty.", MapQuery = "Karabük Üniversitesi Diş Hekimliği Fakültesi" },
                new Building { Name = "Faculty of Health Sciences", Category = "Health", Description = "Health sciences faculty.", MapQuery = "Karabük Üniversitesi Sağlık Bilimleri Fakültesi" },
                new Building { Name = "Faculty of Letters (Edebiyat)", Category = "Academic", Description = "Letters faculty.", MapQuery = "Karabük Üniversitesi Edebiyat Fakültesi" },
                new Building { Name = "University Stadium", Category = "Sports", Description = "Sports facilities of the university.", MapQuery = "Karabük Üniversitesi Stadyum" }
            };
        }

        public static List<MealDay> Meals()
        {
            return new List<MealDay>
            {
                new MealDay { Day = DayOfWeek.Monday, Soup = "Ezogelin Çorba / Sebze Çorba" },
                new MealDay { Day = DayOfWeek.Tuesday },
                new MealDay { Day = DayOfWeek.Wednesday },
                new MealDay { Day = DayOfWeek.Thursday },
                new MealDay { Day = DayOfWeek.Friday }
            };
        }

        public static List<TransportRoute> Routes()
        {
            return new List<TransportRoute>
            {
                new TransportRoute { Name = "City centre to campus (municipal bus)", Operator = "Karabük Belediyesi", Stops = "City centre - Karabük University campus", Times = "Check the municipality timetable", Notes = "Municipal buses run between the city centre and the campus." },
                new TransportRoute { Name = "Safranbolu to Karabük (minibus)", Operator = "Minibus operators", Stops = "Safranbolu - Karabük city centre - campus", Times = "Confirm times with the minibus company", Notes = "Used by many students who commute from Safranbolu." }
            };
        }

        public static List<Problem> Problems()
        {
            return new List<Problem>
            {
                new Problem { Category = "Account", Title = "I forgot my student portal password", Solution = "Use the password reset option in the student information system (OBS)." },
                new Problem { Category = "Cafeteria", Title = "I cannot use the cafeteria", Solution = "Open a Yapı Kredi account and add your IBAN in OBS. Then check the card balance at the cafeteria." },
                new Problem { Category = "Cafeteria", Title = "I need a meal bursary", Solution = "Fill in the meal bursary form from the Health, Culture and Sports Department (SKS) website." },
                new Problem { Category = "Library", Title = "I do not know the library hours", Solution = "Check the library website (kutuphane.karabuk.edu.tr) before you go." },
                new Problem { Category = "Transport", Title = "I missed the bus to campus", Solution = "Use the next municipal bus. Check the municipality timetable for the next departure." },
                new Problem { Category = "Housing", Title = "I need a dormitory", Solution = "Apply through KYK (Credit and Dormitories Institution). Karabük has KYK dormitories for men and women." },
                new Problem { Category = "Academic", Title = "My class schedule has a time conflict", Solution = "Talk to your academic advisor before the add/drop deadline." }
            };
        }

        public static List<Post> SamplePosts()
        {
            return new List<Post>
            {
                new Post { Title = "How do I pass a string array to a method in C#?", Body = "Sample post. I keep getting an error when I pass a string array as a parameter. Any tips?", Category = "Question", Department = "Bilgisayar ve Bilişim Bilimleri Fakültesi", Author = "Sample student" },
                new Post { Title = "Looking for a study group for Numerical Analysis", Body = "Sample post. Anyone want to practice root-finding and interpolation together?", Category = "Help wanted", Department = "Mühendislik ve Doğa Bilimleri Fakültesi", Author = "Sample student" }
            };
        }

        public static List<Announcement> Announcements()
        {
            return new List<Announcement>
            {
                new Announcement { Title = "Virtual campus tour is online", Body = "Explore the campus online with the 360-degree tour: https://kbusanaltur.karabuk.edu.tr/", Source = "karabuk.edu.tr" },
                new Announcement { Title = "Library announcements", Body = "Follow maintenance notices and working-hour changes on kutuphane.karabuk.edu.tr", Source = "kutuphane.karabuk.edu.tr" }
            };
        }
    }
}
