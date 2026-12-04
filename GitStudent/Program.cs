        // متد جستجوی دانشجو (نفر دوم - پوریا)
        static void SearchStudent()
        {
            Console.Write("Enter student name or ID to search: ");
            string? query = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(query))
            {
                Console.WriteLine("Search term cannot be empty.");
                return;
            }

            // جستجوی غیرحساس به حروف بزرگ/کوچک در نام و شماره دانشجویی
            var matches = students.Where(s =>
                s.Name.Contains(query.Trim(), StringComparison.OrdinalIgnoreCase) ||
                s.StudentId.Contains(query.Trim(), StringComparison.OrdinalIgnoreCase)).ToList();

            if (matches.Count == 0)
            {
                Console.WriteLine("No student found matching your search.");
                return;
            }

            Console.WriteLine($"Found {matches.Count} student(s):");
            foreach (var s in matches)
            {
                Console.WriteLine($"- {s.Name} | ID: {s.StudentId} | Major: {s.Major}");
            }
        }

        // متد اضافه کردن دانشجو (نفر اول)
        static void AddStudent()
        {
            Console.Write("Enter student name: ");
            string? name = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(name))
            {
                Console.WriteLine("Name cannot be empty.");
                return;
            }

            Console.Write("Enter student ID: ");
            string? id = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(id))
            {
                Console.WriteLine("Student ID cannot be empty.");
                return;
            }

            Console.Write("Enter major: ");
            string? major = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(major))
            {
                Console.WriteLine("Major cannot be empty.");
                return;
            }

            students.Add(new Student(name.Trim(), id.Trim(), major.Trim()));
            Console.WriteLine($"Student '{name.Trim()}' added successfully.");
        }