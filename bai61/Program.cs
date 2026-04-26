using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace HoTen_masv_proj61
{
    // 1. Tạo lớp Person
    class Person
    {
        // Khai báo các backing fields (biến private)
        private int id;
        private string name;
        private string address;

        // Thuộc tính Id có logic kiểm tra trong set
        public int Id
        {
            get { return id; }
            set
            {
                if (value < 0)
                {
                    Console.WriteLine(" -> Lỗi: ID không được âm! Đã tự động gán ID = 0.");
                    id = 0;
                }
                else
                {
                    id = value;
                }
            }
        }

        // Thuộc tính Name có logic sửa đổi chuỗi trong set
        public string Name
        {
            get { return name; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    name = "Chưa có tên";
                }
                else
                {
                    name = value.Trim(); // Tự động cắt khoảng trắng ở hai đầu
                }
            }
        }

        // Thuộc tính Address có logic sửa đổi chuỗi trong set
        public string Address
        {
            get { return address; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    address = "Chưa có địa chỉ";
                }
                else
                {
                    address = value.Trim();
                }
            }
        }

        public Person() { }

        public Person(int id, string name)
        {
            Id = id;       // Gán qua Property để chạy qua logic kiểm tra
            Name = name;   // Gán qua Property để chạy qua logic kiểm tra
        }

        public virtual void Input()
        {
            Console.Write("Nhap ID: ");
            Id = int.Parse(Console.ReadLine()); // Sẽ kích hoạt khối 'set' của Id

            Console.Write("Nhap Ten: ");
            Name = Console.ReadLine(); // Sẽ kích hoạt khối 'set' của Name

            Console.Write("Nhap Dia chi: ");
            Address = Console.ReadLine();
        }

        public virtual void Output()
        {
            Console.Write($"ID: {Id,-5} | Ten: {Name,-15} | Dia chi: {Address,-15}");
        }
    }

    // 2. Tạo lớp Student kế thừa Person
    class Student : Person
    {
        private byte maths;
        private byte physics;

        // Thuộc tính có logic kiểm tra điểm (0 - 10)
        public byte Maths
        {
            get { return maths; }
            set
            {
                if (value > 10)
                {
                    Console.WriteLine(" -> Lỗi: Điểm Toán > 10. Đã tự động gán = 10.");
                    maths = 10;
                }
                else
                {
                    maths = value;
                }
            }
        }

        // Thuộc tính có logic kiểm tra điểm (0 - 10)
        public byte Physics
        {
            get { return physics; }
            set
            {
                if (value > 10)
                {
                    Console.WriteLine(" -> Lỗi: Điểm Lý > 10. Đã tự động gán = 10.");
                    physics = 10;
                }
                else
                {
                    physics = value;
                }
            }
        }

        public Student() : base() { }

        public Student(int id, string name, byte maths, byte physics) : base(id, name)
        {
            Maths = maths;     // Kích hoạt logic set
            Physics = physics; // Kích hoạt logic set
        }

        public override void Input()
        {
            base.Input();

            Console.Write("Nhap diem Toan: ");
            Maths = byte.Parse(Console.ReadLine()); // Kích hoạt logic set

            Console.Write("Nhap diem Ly: ");
            Physics = byte.Parse(Console.ReadLine()); // Kích hoạt logic set
        }

        // Phương thức Total() theo yêu cầu của đề
        public int Total()
        {
            return Maths + Physics;
        }

        /* 
         * LƯU Ý THÊM: Nếu đề bài KHÔNG bắt buộc phải dùng phương thức Total(), 
         * bạn hoàn toàn có thể tạo ra 1 Property GET CÓ TÍNH TOÁN như sau:
         * 
         * public int TotalScore
         * {
         *     get { return Maths + Physics; }
         * }
         */

        public override void Output()
        {
            base.Output();
            Console.WriteLine($" | Toan: {Maths,-4} | Ly: {Physics,-4} | Tong diem: {Total()}");
        }
    }

    // 3. Lớp Program (Giữ nguyên như cũ)
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            List<Student> studentList = new List<Student>();
            int choice = 0;

            do
            {
                Console.WriteLine("\n========== QUẢN LÝ SINH VIÊN ==========");
                Console.WriteLine("1. Thêm một sinh viên");
                Console.WriteLine("2. Hiển thị danh sách sinh viên");
                Console.WriteLine("3. Tìm kiếm sinh viên theo ID");
                Console.WriteLine("4. Tìm kiếm sinh viên theo Address");
                Console.WriteLine("5. Xóa một sinh viên theo ID");
                Console.WriteLine("6. Kết thúc chương trình");
                Console.WriteLine("=======================================");
                Console.Write("Mời bạn chọn chức năng (1-6): ");

                if (!int.TryParse(Console.ReadLine(), out choice))
                {
                    Console.WriteLine("Lựa chọn không hợp lệ!");
                    continue;
                }

                switch (choice)
                {
                    case 1:
                        Console.WriteLine("\n--- THÊM SINH VIÊN ---");
                        Student st = new Student();
                        st.Input();
                        studentList.Add(st);
                        Console.WriteLine("Thêm sinh viên thành công!");
                        break;
                    case 2:
                        Console.WriteLine("\n--- DANH SÁCH SINH VIÊN ---");
                        if (studentList.Count == 0) Console.WriteLine("Danh sách trống!");
                        else foreach (var s in studentList) s.Output();
                        break;
                    case 3:
                        Console.Write("Nhập ID cần tìm: ");
                        int searchId = int.Parse(Console.ReadLine());
                        var foundById = studentList.FirstOrDefault(s => s.Id == searchId);
                        if (foundById != null) foundById.Output();
                        else Console.WriteLine("Không tìm thấy!");
                        break;
                    case 4:
                        Console.Write("Nhập địa chỉ cần tìm: ");
                        string searchAddress = Console.ReadLine().ToLower();
                        var foundByAddress = studentList.Where(s => s.Address.ToLower().Contains(searchAddress)).ToList();
                        if (foundByAddress.Count > 0) foreach (var s in foundByAddress) s.Output();
                        else Console.WriteLine("Không tìm thấy!");
                        break;
                    case 5:
                        Console.Write("Nhập ID cần xóa: ");
                        int deleteId = int.Parse(Console.ReadLine());
                        if (studentList.RemoveAll(s => s.Id == deleteId) > 0) Console.WriteLine("Xóa thành công!");
                        else Console.WriteLine("Không tìm thấy ID này!");
                        break;
                    case 6:
                        Console.WriteLine("Tạm biệt!");
                        break;
                    default:
                        Console.WriteLine("Chức năng không hợp lệ!");
                        break;
                }
            } while (choice != 6);
        }
    }
}