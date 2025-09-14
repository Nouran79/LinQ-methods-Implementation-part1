namespace LinQ_day1
{

  

    public class Employee
    {
        public Employee(int id, string name)
        {
            Id = id;
            Name = name;
        }

        public int Id { get; set; }
        public string Name { get; set; }
    }


    public static class LinQMethods
    {
       
        public static List<Employee> TakeMethod(this List<Employee> emps, int count) 
        {
            List<Employee> returnedList = new List<Employee>();
            int Count = 0;
            foreach (Employee emp in emps)
            {
                returnedList.Add(emp);
                Count++;
                if (Count == count)
                {
                    break;
                }
            }
            return returnedList;
        }
        public static List<Employee> SkipMethod(this List<Employee> emps, int count)
        {
            List<Employee> returnedList = new List<Employee>();
            int Count = 0;
            foreach (Employee emp in emps)
            {
                Count++;
                if (Count <= count)
                {
                    continue;
                }
                returnedList.Add(emp);

            }
            return returnedList;
        }
        public static List<Employee> SkipLastMethod(this List<Employee> emps, int count)
        {
            //0 1 2 3 4 5 6 => 7
            //skip last 3 - Take 4 
            int Len = emps.Count();
            int neededCount = Len - count;
            List<Employee> returnedList = new List<Employee>();
            int Count = 0;
            foreach (Employee emp in emps)
            {
                returnedList.Add(emp);
                Count++;
                if (Count == neededCount)
                {
                    break;
                }
            }
            return returnedList;
        }
        public static List<Employee> SkipLastMethod_AnotherWay(this List<Employee> emps, int count)
        {
            //0 1 2 3 4 5 6 => 7
            //skip last 3 - Take 4 
            int Len = emps.Count();
            int neededCount = Len - count;
            return emps.TakeMethod(neededCount);
        }
        public static List<Employee> TakeLastMethod(this List<Employee> emps, int count)
        {
            //0 1 2 3 4 5 6 => 7
            //take last 3 - skip 4
            int Len = emps.Count();
            int skippedCount = Len - count;
            return emps.SkipMethod(skippedCount);
        }

        public static List<Employee> TakeWhileMethod(this List<Employee> emps, Func<Employee,bool> f)
        {
            List<Employee> returnedList = new List<Employee>();
            foreach (Employee emp in emps)
            {
                if (f.Invoke(emp))
                {
                    returnedList.Add(emp);
                }
                else
                {
                    break;
                }
            }
            return returnedList;
        }
        public static List<Employee> SkipWhileMethod(this List<Employee> emps, Func<Employee, bool> f)
        {
            bool takeThis = false;
            List<Employee> returnedList = new List<Employee>();
            foreach (Employee emp in emps)
            {
                if (!takeThis)
                {
                    if (f.Invoke(emp))
                    {
                        continue;
                    }
                    else
                    {
                        takeThis = true;
                    }
                }
                returnedList.Add(emp);
            }
            return returnedList;
        }
    }
    public class Program
    {
        public static void Main(string[] args)
        {
            List<Employee> emps = [
                new(1, "Essam"),
                new(2, "Omar"),
                new(3, "Osama"),
                new(4, "Maha")
                ];

            var res = emps.SkipWhileMethod(a => a.Name != "Omar");
            foreach (var item in res)
            {
                 Console.WriteLine(item.Name);
            }
        }
    }
    
}