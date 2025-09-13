using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BT2
{
    internal class Program
    {
        public class student
        {
            public int Ma { set; get; }
            public string ten { set; get; }
            public int Tuoi { set; get; }
            public student(int ma, string ten, int tuoi)
            {
                this.Ma = ma;
                this.ten = ten;
                this.Tuoi = tuoi;
            }
        }
        static void Main(string[] args)
        {
            List<student> list = new List<student>();
            list.Add(new student(1, "Anh", 15));
            list.Add(new student(2, "Beo", 17));
            list.Add(new student(3, "Chao",19));
            list.Add(new student(4, "Deo", 21));
            list.Add(new student(5, "Evi", 13));
            int chon;
            Console.WriteLine("1. In toan bo danh sach sinh vien");
            Console.WriteLine("2. In sinh vien co tuoi tu 15 den 18");
            Console.WriteLine("3. In sinh vien co ten bat dau bang 'A'");
            Console.WriteLine("4. In tong tuoi cua tat ca sinh vien");
            Console.WriteLine("5. In sinh vien co tuoi lon nhat");
            Console.WriteLine("6. Sap xep danh sach sinh vien tang dan theo tuoi");
            Console.WriteLine("0. Thoat");
            do
            {
                Console.Write("Nhap lua chon: ");
                chon = int.Parse(Console.ReadLine());
                switch (chon)
                {
                    case 1:
                        //in toan bo danh sach
                        Console.WriteLine("Danh sach sinh vien:");
                        list.ForEach(sv => Console.WriteLine("Ma: {0}, Ten: {1}, Tuoi: {2}", sv.Ma, sv.ten, sv.Tuoi));
                        break;
                    case 2:
                        //in sv tu 15->18
                        Console.WriteLine("Sinh vien tu 15 den 18 tuoi:");
                        var sv15_18 = list.Where(sv => sv.Tuoi >= 15 && sv.Tuoi <= 18);
                        foreach (var sv in sv15_18)
                        {
                            Console.WriteLine("Ma: {0}, Ten: {1}, Tuoi: {2}", sv.Ma, sv.ten, sv.Tuoi);
                        }
                        break;
                    case 3:
                        //in sv co ten bang 'A'
                        Console.WriteLine("Sinh vien co ten bat dau bang 'A':");
                        var svA = list.Where(sv => sv.ten.StartsWith("A"));
                        foreach (var sv in svA)
                        {
                            Console.WriteLine("Ma: {0}, Ten: {1}, Tuoi: {2}", sv.Ma, sv.ten, sv.Tuoi);
                        }
                        break;
                    case 4:
                        //in tong tuoi cua tat ca sv
                        Console.WriteLine("Tong tuoi cua tat ca sinh vien:");
                        var tongTuoi = list.Sum(sv => sv.Tuoi);
                        Console.WriteLine("Tong tuoi: {0}", tongTuoi);
                        break;
                    case 5:
                        //in sv co tuoi lon nhat
                        Console.WriteLine("Sinh vien co tuoi lon nhat:");
                        int maxTuoi = list.Max(sv => sv.Tuoi);
                        var svMaxTuoi = list.Where(sv => sv.Tuoi == maxTuoi);
                        foreach (var sv in svMaxTuoi)
                        {
                            Console.WriteLine("Ma: {0}, Ten: {1}, Tuoi: {2}", sv.Ma, sv.ten, sv.Tuoi);
                        }
                        break;
                    case 6:
                        //sap xep tang theo tuoi
                        Console.WriteLine("Danh sach sinh vien sap xep tang dan theo tuoi:");
                        var svSorted = list.OrderBy(sv => sv.Tuoi);
                        foreach (var sv in svSorted)
                        {
                            Console.WriteLine("Ma: {0}, Ten: {1}, Tuoi: {2}", sv.Ma, sv.ten, sv.Tuoi);
                        }
                        break;
                    case 0:
                        break;
                    default:
                        Console.WriteLine("Khong hop le");
                        break;
                }

            } while (chon >= 1 && chon <= 6);
            Console.ReadKey();
        }
    }
}
