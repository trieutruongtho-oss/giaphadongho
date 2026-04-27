namespace giaphadongho.Models
{
    public class Person
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public DateTime BirthDate { get; set; }

        public int? ParentId { get; set; }
        public Person? Parent { get; set; }

        public List<Person> Children { get; set; } = new();

        /// <summary>
        /// Tính tuổi của người
        /// </summary>
        public int GetAge()
        {
            var today = DateTime.Today;
            var age = today.Year - BirthDate.Year;
            if (BirthDate.Date > today.AddYears(-age))
                age--;
            return age;
        }

        /// <summary>
        /// Kiểm tra dữ liệu hợp lệ
        /// </summary>
        public string? Validate()
        {
            if (string.IsNullOrWhiteSpace(Name))
                return "Tên không được để trống";

            if (BirthDate == default(DateTime))
                return "Ngày sinh không được để trống";

            if (BirthDate > DateTime.Today)
                return "Ngày sinh không thể là ngày tương lai";

            var age = GetAge();
            if (age > 150)
                return "Tuổi không hợp lệ (quá lớn)";

            return null; // Hợp lệ
        }

        /// <summary>
        /// Kiểm tra xem có tạo vòng lặp cha-con không
        /// </summary>
        public bool IsValidParent(Person? potentialParent, List<Person> allPeople)
        {
            if (potentialParent == null)
                return true;

            if (potentialParent.Id == Id)
                return false; // Không thể là cha của chính mình

            // Kiểm tra xem potentialParent có phải là con cháu của người này không
            var descendants = GetAllDescendants(allPeople);
            return !descendants.Any(d => d.Id == potentialParent.Id);
        }

        /// <summary>
        /// Lấy tất cả con cháu
        /// </summary>
        private List<Person> GetAllDescendants(List<Person> allPeople)
        {
            var descendants = new List<Person>();
            var queue = new Queue<Person>(Children);

            while (queue.Count > 0)
            {
                var person = queue.Dequeue();
                descendants.Add(person);
                foreach (var child in person.Children)
                    queue.Enqueue(child);
            }

            return descendants;
        }
    }
}
