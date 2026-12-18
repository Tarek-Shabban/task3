

namespace task3

{
    class Student
    {

        public int StudentId { get; set; }
        public string studentName { get; set; }
        public int Age { get; set; }

        List<Course> Courses { get; set; } = new List<Course>();


        public Student(string studentName, int Age, int id)
        {

            this.studentName = studentName;
            this.Age = Age;
            this.StudentId = id;
        }
        public bool Enroll(Course course)
        {

            Courses.Add(course);
            return true;


        }

        public string print_Details_Student()
        {
            return studentName + " " + Age.ToString() + " " + StudentId.ToString();
        }
    }
    ////////////
    class Instructor
    {
        public int InstructorId { get; set; }
        public string InstructorName { get; set; }
        public string specialization { get; set; }

        public Instructor(int instructorId, string instructorName, string specialization)
        {
            this.InstructorId = instructorId;
            this.InstructorName = instructorName;
            this.specialization = specialization;
        }

        public string print_Details_Instructor()
        {

            return InstructorName + " " + specialization + " " + InstructorId.ToString();

        }



    }
    
    class Course
    {
        public int CourseId { get; set; }
        public string title { get; set; }
        public Instructor instructor { get; set; }

        public Course(int courseId, string title, Instructor instructor)
        {
            this.CourseId = courseId;
            this.title = title;
            this.instructor = instructor;
        }

        public string print_Details_Course()

        {

            return title + " " + CourseId.ToString() + " " + instructor.InstructorName;

        }

    }
    //////////////////
    class StudentManger
    {
        public List<Student> Students = new List<Student>();
        public List<Course> Courses = new List<Course>();
        public List<Instructor> instructors = new List<Instructor>();

        public bool AddStudent(Student student)
        {
            bool result = true;
            foreach (Student s in Students)
            {
                if (s.StudentId == student.StudentId)
                {
                    result = false;
                    break;
                }
                else
                {
                    result = true;

                }
            }
            if (result)
            {
                Students.Add(student);
            }
            return result;
        }

        public bool AddCourse(Course course)
        {
            bool result = false;
            foreach (Course c in Courses)
            {
                if (c.CourseId == course.CourseId)
                {
                    result = false;
                    break;
                }
                else
                {
                    result = true;
                }
            }
            if (result)
            {
                Courses.Add(course);
            }
            return result;
        }

        public bool AddInstructor(Instructor Instructor)
        {
            bool result = false;
            foreach (Instructor i in instructors)
            {
                if (i.InstructorId == Instructor.InstructorId)
                {
                    result = false;
                    break;
                }
                else
                {
                    result = true;
                }
            }
            if (result)
            {
                instructors.Add(Instructor);
            }
            return result;
        }

        public Student FindStudent(int studentid)
        {

            foreach (Student student in Students)
            {
                if (student.StudentId == studentid)
                {
                    return student;

                }

            }
            return null;


        }

        public Course FindCourse(int course_id) // 
        {

            foreach (Course course in Courses)
            {
                if (course.CourseId == course_id)
                {
                    return course;

                }

            }
            return null;

        }

        public Course Find_Course(string course_Name)
        {

            foreach (Course course in Courses)
            {
                if (course.title == course_Name)
                {
                    return course;

                }

            }
            return null;

        }

        public Instructor FindInstructor(int Instructor_id)
        {

            foreach (Instructor instructor in instructors)
            {
                if (instructor.InstructorId == Instructor_id)
                {
                    return instructor;

                }
            }
            return null;

        }
        ////////
        public bool Enroll_Student_In_Course(int studentid, int courseid)
        {
            Student student = FindStudent(studentid);
            Course course = FindCourse(courseid);
            if (student != null && course != null)
            {
                student.Enroll(course);
                return true;
            }
            else
            {
                return false;
            }
        }

    }


    internal class Program
    {
        static void Main(string[] args)

        {
            StudentManger studentM = new StudentManger();

            do
            {
                Console.WriteLine("1. Add Student");
                Console.WriteLine("2. Add Instructor");
                Console.WriteLine("3. Add Course");
                Console.WriteLine("4. Enroll Student in Course");
                Console.WriteLine("5. Show All Students");
                Console.WriteLine("6. Show All Courses");
                Console.WriteLine("7. Show All Instructors");
                Console.WriteLine("8. Find Student by id ");
                Console.WriteLine("9. Find  Course by id ");

                Console.WriteLine("10. Exit");
                Console.Write("Enter your number: ");
                int number = Convert.ToInt32(Console.ReadLine());

                if (number == 1)
                {
                    Console.Write(" Enter Student_Name: ");
                    string name = Console.ReadLine();
                    Console.Write(" Enter Student_Id: ");
                    int id = Convert.ToInt32(Console.ReadLine());
                    Console.Write(" Enter Student_Age: ");
                    int age = Convert.ToInt32(Console.ReadLine());
                    Student s = new Student(name, age, id);

                    studentM.AddStudent(s);
                    Console.WriteLine("Student added");
                }
                else if (number == 2)
                {

                    Console.Write(" Enter Instructor_Name: ");
                    string name = Console.ReadLine();
                    Console.Write(" Enter Instructor_Id: ");
                    int id = Convert.ToInt32(Console.ReadLine());
                    Console.Write(" Enter Instructor_specialization: ");
                    string specialization_ = Console.ReadLine();
                    Instructor I = new Instructor(id, name, specialization_);
                    studentM.instructors.Add(I);
                    Console.WriteLine("Instructor added");
                }

                else if (number == 3)
                {

                    Console.Write(" Enter Course_Title: ");
                    string name = Console.ReadLine();
                    Console.Write(" Enter Course_Id: ");
                    int id = Convert.ToInt32(Console.ReadLine());
                    Console.Write(" Enter Instructor_Name: ");
                    string name_instructor = Console.ReadLine();
                    Instructor In = null;
                    foreach (Instructor instructor in studentM.instructors)
                    {
                        if (instructor.InstructorName.Contains(name_instructor))
                        {
                            In = instructor;
                            break;
                        }



                    }
                    if (In != null)
                    {
                        studentM.Courses.Add(new Course(id, name, In));

                        Console.WriteLine("Course added");

                    }


                }

                else if (number == 4)
                {
                    Console.Write("Enter StudentId: ");
                    int studentId = Convert.ToInt32(Console.ReadLine());
                    Console.Write("Enter CourseId: ");
                    int courseId = Convert.ToInt32(Console.ReadLine());

                    if (studentM.Enroll_Student_In_Course(studentId, courseId))
                    {

                        Console.WriteLine("Student enrolled in course");
                    }
                    else
                    {
                        Console.WriteLine("Invalid");
                    }
                }
                else if (number == 5)
                {
                    if (studentM.Students.Count != 0)
                    {
                        for (int i = 0; i < studentM.Students.Count; i++)
                        {
                            Console.WriteLine(studentM.Students[i].print_Details_Student());
                        }
                    }
                    else
                    {
                        Console.WriteLine("[] - List is empty");
                    }
                }
                ////// .... show all courses
                else if (number == 6)
                {
                    if (studentM.Courses.Count != 0)
                    {
                        for (int i = 0; i < studentM.Courses.Count; i++)
                        {
                            Console.WriteLine(studentM.Courses[i].print_Details_Course());
                        }
                    }
                    else
                    {
                        Console.WriteLine("[] - List is empty");
                    }

                }

                else if (number == 7)
                {
                    if (studentM.instructors.Count != 0)
                    {
                        for (int i = 0; i < studentM.instructors.Count; i++)
                        {
                            Console.WriteLine(studentM.instructors[i].print_Details_Instructor());
                        }
                    }
                    else
                    {
                        Console.WriteLine("[] - List is empty");
                    }
                }

                else if (number == 8)
                {

                    Console.Write("Enter Student_id: ");
                    int id = Convert.ToInt32(Console.ReadLine());
                    Student s = studentM.FindStudent(id);
                    if (s != null)
                    {
                        Console.WriteLine(s.print_Details_Student());
                    }
                    else
                    {
                        Console.WriteLine("Student not found");
                    }
                }

                else if (number == 9)
                {
                    Console.Write("Enter Course_id :");
                    int id = Convert.ToInt32(Console.ReadLine());
                    Course x = studentM.FindCourse(id);
                    if (x != null)
                    {
                        Console.WriteLine(x.print_Details_Course());
                    }
                    else
                    {
                        Console.WriteLine("Course not found");
                    }

                }

                else if (number == 12)
                {
                    break;
                }



                Console.WriteLine();

            } while (true);
        }
    }
}