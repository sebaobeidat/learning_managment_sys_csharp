using System;
using System.Collections.Generic;
using System.Data.OleDb;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;

namespace project_30
{
    [Serializable]
    class student
    {
        private string userName;
        private string Password;
        private float GPA;
        private int Total_CHs;
        private bool Enabled;
        private int oldCHs;
        List<course> attendedCourses = new List<course>();
        List<Grade> grades = new List<Grade>();
        public student(string name, string password, bool enabled)
        {
            userName = name;
            Password = password;
            Enabled = enabled;
            GPA = 0;
            Total_CHs = 0;
            oldCHs = 0;
        }
        public string getName()
        {
            return userName;
        }
        public string getpassword()
        {
            return Password;
        }
        public bool getStatus()
        {
            return Enabled;
        }
        public void oldCHS()
        {
            oldCHs = 0;
            foreach (Grade g in grades)
            {
                course c = getCourse(g.getID());
                oldCHs += c.get_CHS();
            }
        }
        public void UpdateGPA(string ID, float grade)
        {
            course c = getCourse(ID);
            GPA = ((GPA * oldCHs) + (grade * c.get_CHS())) / (oldCHs + c.get_CHS());

        }
        public void updateStatus(bool status)
        {
            Enabled = status;
        }
        public void Update_Total_CHs(int CHS)
        {
            Total_CHs = Total_CHs + CHS;
        }
        public void addNewGrade(string courseID, float f)
        {
            bool found = false;
            foreach (Grade grd in grades)
            {
                if (grd.getID() == courseID)
                {
                    found = true;
                    grd.setGrade(f);
                    break;

                }
            }
            if (!found)
            {
                oldCHS();
                Grade g = new Grade(userName, f, courseID);

                grades.Add(g);
                UpdateGPA(courseID, f);
               
            }

        }
        public float GetGrade(string ID)
        {
            float grd = 0;
            for (int i = 0; i < grades.Count; i++)
            {
                if (grades[i].getID() == ID)
                {
                    grd = (grades[i].GetGrade());
                }

            }
            return grd;

        }
        public void addNewCourse(course newCourse)
        {
            attendedCourses.Add(newCourse);
        }
        public course getCourse(string courseID)
        {
            for (int i = 0; i < attendedCourses.Count; i++)
            {
                if (attendedCourses[i].getID() == courseID)
                {
                    return attendedCourses[i];
                }
            }

            throw new ArgumentException("Course ID not correct");

        }
       public List<string> getCoursesID()  
        {
            List<string> temp = new List<string>();
            for (int i = 0; i < attendedCourses.Count; i++)
            {
                temp.Add(attendedCourses[i].getID());
            }
            return temp;
        }
        public void displayCoursesID()
        {
            for (int i = 0; i < attendedCourses.Count; i++)
            {
                Console.WriteLine(attendedCourses[i].getID());
            }
            
        }
        public void ViewAcademicRecord()
        {
            Console.WriteLine("Course      Grade");
            float grd = 0;
            for (int i = 0; i < attendedCourses.Count; i++)
            {

                string courseid = attendedCourses[i].getID();
                grd = GetGrade(courseid);
                Console.WriteLine((i + 1) + ":" + courseid + "   " + grd);
            }
            Console.WriteLine();
            Console.WriteLine("GPA:   " + GPA.ToString("F2"));
            Console.WriteLine();
            Console.WriteLine("Total Credit Hours: " + Total_CHs);
        }

    }

    ////////////////////////////////////////////////

    [Serializable]
    class teacher
    {
        private string UserName;
        private string Password;
        private List<course> CourseList = new List<course>();

        public teacher(string userName, string password)
        {
            UserName = userName;
            Password = password;
        }
        public string getName()
        {
            return UserName;
        }
        public string getPassword()
        {
            return Password;
        }
        public void addCourse(course newCourse)
        {
            CourseList.Add(newCourse);
        }
        public course getCourse(string courseID)
        {
            for (int i = 0; i < CourseList.Count; i++)
            {
                if (CourseList[i].getID() == courseID)
                {
                    return CourseList[i];
                }
            }
            throw new ArgumentException("Course ID not correct");

        }
        public void displayCoursesID()
        {
            for (int i = 0; i < CourseList.Count; i++)
            {
                Console.WriteLine(CourseList[i].getID());
            }

        }
        public List<Grade> updateGrades(string courseID)
        {
            float f = 0;
            course c = getCourse(courseID);
            List<student> stList = c.getStudentsList();
            List<Grade> grdList = new List<Grade>();

            for (int i = 0; i < stList.Count; i++)
            {
                Console.WriteLine("please enter Grade for: ");
                Console.Write(stList[i].getName() + ":   ");   
                string grde = Console.ReadLine();         // reading the grade from teacher
                f = float.Parse(grde);           // to convert from string to float
                if (f <= 4 && f > 0)
                {
                    stList[i].addNewGrade(courseID, f);

                    Grade g = new Grade(stList[i].getName(), f, courseID);
                    grdList.Add(g);
                } //adding the grade to student's record
                else { Console.WriteLine("Grade must be between'0' and '4' "); }

            }

            return grdList;


        }
        public void getGrades(string CourseID)
        {
            course c = getCourse(CourseID);
            List<student> temp = c.getStudentsList();    
            float sum = 0;                               
            for (int i = 0; i < temp.Count; i++)
            {
                Console.WriteLine((i + 1) + ": " + temp[i].getName() + "    " + temp[i].GetGrade(CourseID));   
                sum += temp[i].GetGrade(CourseID);
            }
            Console.WriteLine("Average:  " + (sum / (temp.Count)));  
        }
        public void print()
        {
            Console.WriteLine("name: " + UserName + "   password: " + Password);
            Console.WriteLine("teaches : ");
            if (CourseList.Count == 0) { Console.WriteLine("there is no Courses yet"); }
            for (int j = 0; j < CourseList.Count; j++)
            {
                Console.WriteLine((j + 1) + " :" + CourseList[j].getID());
            }
            Console.WriteLine("*************************************");
        }
    }
    ///////////////////////////////////////////


    [Serializable]
    class course
    {
        private string courseID;
        private int CHs;
        private int capacity;
        private string teacherName;
        private List<student> StudentList = new List<student>();
        private message messages;

        public course(string courseID, int cHs, int capacity, string teacherName)
        {
            this.courseID = courseID;
            CHs = cHs;
            this.capacity = capacity;
            this.teacherName = teacherName;
            messages = new message(courseID);

        }
        public string getID()
        {
            return courseID;
        }
        public int get_CHS()
        {
            return CHs;
        }
        public int getCapacity()
        {
            return capacity;
        }
        public message getMessage()
        {
            return messages;
        }
        public List<student> getStudentsList()
        {
            return StudentList;
        }
        public void addNewStudent(student student)
        {
            if (capacity > StudentList.Count)
            {
                StudentList.Add(student);
                student.Update_Total_CHs(CHs);
            }
            else
            {
                Console.WriteLine("You Can't Add The Student ,The course Is Full");
                Console.WriteLine("*");
            }
        }

        public void addNewMessage(string content)
        {
            messages.AddMessageToList(content);
        }
        public void print()
        {
            Console.WriteLine("courseID:  " + courseID + "  credit hours: " + CHs + "   capacity: " + capacity + "   teacher name: " + teacherName);
            Console.WriteLine("students:");
            for (int i = 0; i < StudentList.Count; i++)
            {
                Console.WriteLine((i + 1) + " : " + StudentList[i].getName());
            }
            Console.WriteLine("messages:");
            messages.print();
           
        }

    }

    ///////////////////////////////////////////////


    [Serializable]
    class Grade
    {
        string stName;
        private float grade;
        private string courseID;

        public Grade(string Name, float grad, string ID)
        {
            this.stName = Name;
            setGrade(grad);
            this.courseID = ID;
        }

        public float GetGrade()
        {
            return grade; 
        }

        public string getID()
        { return courseID; }

        public void setGrade(float f)
        {
            grade = f;
        }

    }
    ////////////////////////////////////////////////

    [Serializable]
    class message
    {
       // private string content;
        private string courseID;
        private List<string> messagesList = new List<string>();
       

       
        public message(string iD)
        {
            courseID = iD;
        }

        public string getID()
        {
            return courseID;
        }
        public void AddMessageToList(string content)
        {
            messagesList.Add(content);
        }
        public void print()
        {
          
            if (messagesList.Count == 0) 
            {
                Console.WriteLine("course : " + courseID);
                Console.WriteLine("No messages yet");
                Console.WriteLine();
            }
            else { 
            Console.WriteLine("course : " + courseID);
            for (int i = 0; i < messagesList.Count; i++)
            {
                Console.WriteLine((i + 1) + ": " + messagesList[i]);
            }
            Console.WriteLine("*");
                 }
            Console.WriteLine();
        }

    }

    //////////////////////////////////////////////////


    [Serializable]
    class Admin
    {
        private string userName;
        private string pass;

        public Admin(string userName, string pass)
        {
            this.userName = userName;
            this.pass = pass;
        }

        public string getUserName()
        {
            return userName;
        }
        public string getPassword()
        {
            return pass;
        }


    }

    [Serializable]
    class system
    {
        private List<student> studentList = new List<student>();
        private List<teacher> teachersList = new List<teacher>();
        private List<course> courseList = new List<course>();
        private List<message> messagesList = new List<message>();
        private List<Grade> gradeList = new List<Grade>();
        Admin admin = new Admin("admin", "00");

     
        public system()
        {
          // uploadDataToSystem();
            LoadData();
            loginScreen();
        }

       
        public void uploadDataToSystem()
        {
           
            //students
            student s1 = new student("omar", "111", true);
            student s2 = new student("samer", "222", true);
            student s3 = new student("ruba", "333", false);
            student s4 = new student("reem", "444", true);
            studentList.Add(s1);
            studentList.Add(s2);
            studentList.Add(s3);
            studentList.Add(s4);


            //teachers:
            teacher t1 = new teacher("ahmad", "11");
            teachersList.Add(t1);
            teacher t2 = new teacher("ali", "22");
            teachersList.Add(t2);
            teacher t3 = new teacher("rashed", "33");
            teachersList.Add(t3);


            //courses:
            course c1 = new course("cpe200", 1, 3, "ahmad");
            t1.addCourse(c1);                                      
            c1.addNewStudent(s1);                               
            s1.addNewCourse(c1);   
            c1.addNewStudent(s3);                               
            s3.addNewCourse(c1);                               
            courseList.Add(c1);
            messagesList.Add(c1.getMessage());

            course c2 = new course("cpe352", 3, 4, "ali");
            t2.addCourse(c2);                             
            c2.addNewStudent(s4);                         
            s4.addNewCourse(c2);                          
            courseList.Add(c2);
            messagesList.Add(c2.getMessage());

            course c3 = new course("cs320", 4, 3, "rashed");
            t3.addCourse(c3);                            
            c3.addNewStudent(s2);                        
            s2.addNewCourse(c3);                         
            courseList.Add(c3);
            messagesList.Add(c3.getMessage());

            course c4 = new course("ee410", 5, 2, "ahmad");
            t1.addCourse(c4);                            
            c4.addNewStudent(s1);                        
            s1.addNewCourse(c4);                         
            courseList.Add(c4);
            messagesList.Add(c4.getMessage());


            // Grades
            s1.addNewGrade("cpe200", 3.25f);
            Grade g1 = new Grade("omar", 3.25f, "cpe200");
            gradeList.Add(g1);
            s1.addNewGrade("ee410", 3.15f);
            Grade g2 = new Grade("omar", 3.15f, "ee410");
            gradeList.Add(g2);
            s3.addNewGrade("cpe200", 2.85f);
            Grade g3 = new Grade("ruba", 2.85f, "cpe200");
            gradeList.Add(g3);
            s4.addNewGrade("cpe352", 3f);
            Grade g4 = new Grade("reem", 3f, "cpe352");
            gradeList.Add(g4);
            s2.addNewGrade("cs320", 3.65f);
            Grade g5 = new Grade("samer", 3.65f, "cs320");
            gradeList.Add(g5);


            save();
        }

         //deserialize
        public void LoadData()
        {
            desstudents("students.txt");
            desgrades("grades.txt");
            desmessages("messages.txt");
            descourses("courses.txt");
            desteachers("teachers.txt");
        }
        public void desgrades(string fileName)
        {
            FileStream fs2 = new FileStream(fileName, FileMode.Open);
            BinaryFormatter bf2 = new BinaryFormatter();
            gradeList = (List<Grade>)bf2.Deserialize(fs2);
            fs2.Close();
        }
        public void desmessages(string fileName)
        {
            FileStream fs2 = new FileStream(fileName, FileMode.Open);
            BinaryFormatter bf2 = new BinaryFormatter();
            messagesList = (List<message>)bf2.Deserialize(fs2);
            fs2.Close();
        }
        public void descourses(string fileName)
        {
            FileStream fs2 = new FileStream(fileName, FileMode.Open);
            BinaryFormatter bf2 = new BinaryFormatter();
            courseList = (List<course>)bf2.Deserialize(fs2);
            fs2.Close();
        }
        public void desteachers(string fileName)
        {
            FileStream fs2 = new FileStream(fileName, FileMode.Open);
            BinaryFormatter bf2 = new BinaryFormatter();
            teachersList = (List<teacher>)bf2.Deserialize(fs2);
            fs2.Close();
        }
        public void desstudents(string fileName)
        {
            FileStream fs2 = new FileStream(fileName, FileMode.Open);
            BinaryFormatter bf2 = new BinaryFormatter();
            studentList = (List<student>)bf2.Deserialize(fs2);
            fs2.Close();
        }
        public void loginScreen()
        {

            Console.WriteLine("1-Login as administrator");
            Console.WriteLine("2-Login as teacher");
            Console.WriteLine("3-Login as student");
            Console.WriteLine("4-Exit");
            Console.WriteLine();
            Console.WriteLine("Enter your choice:");
            string choice = Console.ReadLine();
            Console.WriteLine();


            switch (choice)
            {
                case "1":
                    login("1");
                    break;
                case "2":
                    login("2");
                    break;
                case "3":
                    login("3");
                    break;
                case "4":
                    {
                       
                        Console.WriteLine();
                    }
                    break;
                default:
                    {
                        Console.WriteLine("Invalid input. Please enter a number between 1 and 4.");
                        loginScreen();
                        break;
                    }
            }
        }
        public void login(string choice)               // determining the user
        {
            Console.Write("enter user name: ");
            string userName = Console.ReadLine();
            Console.Write("enter password: ");
            string password = Console.ReadLine();
            Console.WriteLine();

            if (choice == "1")
            {                                                
                ///check credential for admin
                if (userName == admin.getUserName() && password == admin.getPassword())
                {
                    Console.WriteLine();
                    Console.WriteLine("*");
                    adminChoices();
                }      
                else 
                {
                 Console.WriteLine("username or password are incorrect");
                    Console.WriteLine();
                    Console.WriteLine("*");
                    loginScreen();
                }
            }

            else if (choice == "2")
            {
                ///check credential for teacher
          
                bool found = false;
                foreach (teacher t in teachersList)
                {
                    if (t.getName() == userName && t.getPassword() == password)
                    {
                        Console.WriteLine();
                        Console.WriteLine("*");
                        teacherChoices(t);
                        found = true;
                        break;
                    }
                }
                if (!found)
                {
                    Console.WriteLine("username or password are incorrect");
                    Console.WriteLine();
                    Console.WriteLine("*");
                    loginScreen();
                }
            }
            else if (choice == "3")
            {
                ///check credential for student
                bool sfound = false;
                foreach (student s in studentList)
                {
                    if (s.getName() == userName && s.getpassword() == password && s.getStatus() == true)
                    {
                        Console.WriteLine();
                        Console.WriteLine("*");
                        studentChoices(s);
                        sfound = true;
                        break;
                    }
                    if (s.getName() == userName && s.getpassword() == password && s.getStatus() == false)
                    {
                        Console.WriteLine("You can't login to the system, your account is disabled");
                        Console.WriteLine();
                        Console.WriteLine("*");
                        loginScreen();
                    }
                }
                if (!sfound) 
                {
                    Console.WriteLine("username or password are incorrect"); loginScreen();
                }
            }
            else { Console.WriteLine("Invalid input"); loginScreen(); }

            Console.WriteLine("*");


        }
      
        //admin
        public void adminChoices()
        {
            Console.WriteLine("1-Add New Course");
            Console.WriteLine("2-Add student to a course");
            Console.WriteLine("3-View full information of all course");
            Console.WriteLine("4-Enable/Disable student account");
            Console.WriteLine("5-Logout");
            Console.WriteLine();
            Console.WriteLine("Enter your choice:");
            string choice = Console.ReadLine();
            switch (choice)
            {
                case "1":
                    AddNewCourse();
                    break;
                case "2":
                    AddStudentToCourse();
                    break;
                case "3":
                    ViewFullInformation();
                    break;
                case "4":
                    UpdateStudentStatus();
                    break;
                case "5":
                    logOut();
                    break;
                default:
                    {
                        Console.WriteLine("Invalid input. Please enter a number between 1 and 5.");
                        adminChoices();
                        break;
                    }

            }
        }
        public void AddNewCourse()
        {
            Console.WriteLine("*");
            Console.WriteLine();
            string iD;
            int CHs, capacity;

            Console.WriteLine("Please Enter The following Information :");
            Console.Write("ID :");

            //reading course information:

            iD = Console.ReadLine();
            Console.Write("capacity :");
            capacity = Convert.ToInt32(Console.ReadLine());
            Console.Write("Credit Hours :");
            CHs = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine();
             
            //desplay teachers' names:
            Console.WriteLine("Teachers: ");
            for (int i = 0; i < teachersList.Count; i++)
            {
                Console.WriteLine(teachersList[i].getName());
            }

            //reading teacher's name:
            Console.WriteLine("Enter Teacher's Name: ");

        retry:
            try
            {
                string teacherName = Console.ReadLine();
                teacher teacher = findTeacher(teacherName);                          //finding the specific teacher from the teacher list
                Console.WriteLine();

                //to determine number of students to add
                Console.WriteLine("How many students do you want to add? ");
                Console.WriteLine("Note: you can't add more than " + capacity + " students");
                int stNumber = int.Parse(Console.ReadLine());
                Console.WriteLine();


                //desplay students' names:
                Console.WriteLine("Students: ");
                for (int i = 0; i < studentList.Count; i++)
                {
                    Console.WriteLine(studentList[i].getName());
                }
                Console.WriteLine();

                //adding course to system database
                course newCourse = new course(iD, CHs, capacity, teacherName);
                courseList.Add(newCourse);
                messagesList.Add(newCourse.getMessage());

              

                //adding students to the course:
                Console.WriteLine("Enter student's Name: ");
                string studentName;
                int count = 0;
                do
                {
                    //reading students' names:
                    Console.Write((count + 1) + ": ");
                    studentName = Console.ReadLine();
                    student newStudent = findStudent(studentName);                             //finding the specific student from the student list

                    //adding the student to course record:
                    newCourse.addNewStudent(newStudent);

                    //adding the course to the student record:
                    newStudent.addNewCourse(newCourse);
                    count++;

                }
                while (newCourse.getCapacity() > count && count < stNumber);

                //adding the course to teacher's record:
                teacher.addCourse(newCourse);
            }
            catch (ArgumentException)
            {
                Console.WriteLine("teacher or students name not correct, please retry");
                goto retry;
            }

            Console.WriteLine();
            Console.WriteLine("Course added to the system");
            Console.WriteLine("*");
            Console.WriteLine();
            save();
            adminChoices();

        }
        public void AddStudentToCourse()
        {
            Console.WriteLine("*");
            Console.WriteLine();
            
            //displaying students' name:
            Console.WriteLine("Students: ");
            for (int i = 0; i < studentList.Count; i++)                           // بتعمل ديسبلاي للاسماء 
            {
                Console.WriteLine(studentList[i].getName());
            }
            Console.WriteLine("----------------------------");
            Console.WriteLine("Enter student's Name: ");
        retry:

            try
            {
                //reading student's name:
                string studentName = Console.ReadLine();                     
                Console.WriteLine(); 
                student student = findStudent(studentName);                             //finding the specific student from the student list

                //displaying IDs of all courses that the student is not attending
                List<string> stCourses = student.getCoursesID();                  
                Console.WriteLine("Courses student is not attending:");
                for (int j = 0; j < courseList.Count; j++)   
                {
                    if (!(stCourses.Contains(courseList[j].getID())))
                    {
                        Console.WriteLine(courseList[j].getID());
                    }
                }

                Console.WriteLine("----------------------------");
                //reading course's ID
                Console.WriteLine("Enter course ID");
                string courseName = Console.ReadLine();
                Console.WriteLine();

                
                for (int k = 0; k < courseList.Count; k++)
                {
                    if (courseList[k].getID() == courseName)
                    {
                        //adding the student to the course:
                        courseList[k].addNewStudent(student);
                        //adding the course to the student's record
                        student.addNewCourse(courseList[k]);
                    }
                }
            }
            catch (ArgumentException)
            {
                Console.WriteLine("Student name not correct");
                goto retry;
            }

            Console.WriteLine();
            Console.WriteLine("*");
            Console.WriteLine();
            save();
            adminChoices();
        }
        public void ViewFullInformation()
        {
            Console.WriteLine("*");
            for (int i = 0; i < courseList.Count; i++)
            {
                courseList[i].print();
            }
            Console.WriteLine("*");
            Console.WriteLine();
            adminChoices();
        }
        public void UpdateStudentStatus()
        {
            Console.WriteLine("enable OR disable");
            string Status = Console.ReadLine();
            Console.WriteLine();
            if (Status == "enable")
            {
                int count = 0;
                Console.WriteLine("students with disabled account:");
                for (int i = 0; i < studentList.Count; i++)
                {
                    if (studentList[i].getStatus() == false)
                    {
                        Console.WriteLine(studentList[i].getName());
                        count++;
                    }
                }

                Console.WriteLine();
                if (count == 0)
                {
                    Console.WriteLine("There is no students with disable account");
                    Console.WriteLine();
                    Console.WriteLine("*");
                    adminChoices();
                }
            retry:
                try
                {
                    //reading student's name:
                    Console.WriteLine("enter student name");
                    string studentName = Console.ReadLine();
                    Console.WriteLine();
                    student st = findStudent(studentName);                             //finding the specific student from the student list
                    st.updateStatus(true);                                            //updating the account status 
                    Console.WriteLine();
                    Console.WriteLine("The new status of student's account: " + st.getStatus());

                }
                catch (ArgumentException)
                {
                    Console.WriteLine("student name not correct, please retry");
                    goto retry;
                }
                Console.WriteLine("*");
                Console.WriteLine();
                save();
                adminChoices();
                //end enable

            }
            else if (Status == "disable")
            {
                int count1 = 0;
                Console.WriteLine("students with enabled account:");
                for (int i = 0; i < studentList.Count; i++)
                {
                    if (studentList[i].getStatus() == true)
                    {
                        Console.WriteLine(studentList[i].getName());
                        count1++;
                    }

                }
                if (count1 == 0)
                {
                    Console.WriteLine();
                    Console.WriteLine("There is no students with enabled account");
                    Console.WriteLine();
                    Console.WriteLine("*");
                    adminChoices();
                }
            retry:
                try
                {
                    //reading student's name:  
                    Console.WriteLine();                                             
                    Console.WriteLine("enter student name");
                    string studentName = Console.ReadLine();

                    student st = findStudent(studentName);                                        //finding the specific student from the student list
                    st.updateStatus(false);                                                      //updating the account status 
                    Console.WriteLine("The new status of student's account: " + st.getStatus());
                 
                }
                catch (ArgumentException)
                {
                    Console.WriteLine("student name not correct");
                    goto retry;
                }
                Console.WriteLine("*");
                Console.WriteLine();
                save();
                adminChoices();
            }
            else
            {
                Console.WriteLine("Incorrect input, retry");
                Console.WriteLine("*");
                Console.WriteLine();
                //retry 
                UpdateStudentStatus();

            }

        }
       
        //teacher
       public void teacherChoices(teacher teacher)
        {
            Console.WriteLine("1-Upload grades for a specific course");
            Console.WriteLine("2-send message to students of a specific course");
            Console.WriteLine("3-View grades for a specific course");
            Console.WriteLine("4-Logout");
            Console.WriteLine();
            Console.WriteLine("Enter your choice:");
            string choice = Console.ReadLine();
            switch (choice)
            {
                case "1":
                    UploadGrades(teacher);
                    break;
                case "2":
                    SendMessaegeForSpecificCourse(teacher);
                    break;
                case "3":
                    viewGradesForSpecificCourse(teacher);
                    break;
                case "4":
                    logOut();
                    break;
                default:
                    {
                        Console.WriteLine("Invalid input. Please enter a number between 1 and 4.");
                        teacherChoices(teacher);
                        break;
                    }

            }
        }
       public void UploadGrades(teacher teacher)
        {
            Console.WriteLine("*");
            Console.WriteLine();
            Console.WriteLine("courses you are teaching:  ");
            teacher.displayCoursesID();
            Console.WriteLine();
            Console.WriteLine("Please enter courseID: ");

        retry:
            try
            {
                string courseID = Console.ReadLine();
                List<Grade> grdList = teacher.updateGrades(courseID);    ///    to return the grade and save it in the grade list
                for (int i = 0; i < grdList.Count; i++)
                {
                    gradeList.Add(grdList[i]);                      
                }
            }
            catch (ArgumentException)
            {
                Console.WriteLine("Incorrect course ID");
                goto retry;
            }
            Console.WriteLine();
            Console.WriteLine();
            save();
            teacherChoices(teacher);
        }
     
        public void SendMessaegeForSpecificCourse(teacher teacher) {
            Console.WriteLine("*");
            Console.WriteLine();
            Console.WriteLine("Courses you are teaching");
            teacher.displayCoursesID();                                        ///displaying courses' IDs taught by the current teacher
            Console.WriteLine("please enter course ID: ");
            string courseID = Console.ReadLine();
            course c = findCourse(courseID);
            Console.WriteLine("Write message ");
            string content = Console.ReadLine();
            Console.WriteLine();
            Console.WriteLine("*");
            c.addNewMessage(content);
            messagesList[findMessage(courseID)].AddMessageToList(content);

            Console.WriteLine();
            Console.WriteLine("*");
            save();
            teacherChoices(teacher);


        }
       public void viewGradesForSpecificCourse(teacher teacher)
        {
            Console.WriteLine("*");
            Console.WriteLine();
            Console.WriteLine("Courses you are teaching");
            teacher.displayCoursesID();
            Console.WriteLine();
            Console.WriteLine("please enter course ID: ");
        retry:
            try
            {
                string courseID = Console.ReadLine();
                Console.WriteLine();
                teacher.getGrades(courseID);
            }
            catch
            {
                Console.WriteLine("Course ID not correct.");
                goto retry;
            }
            Console.WriteLine("*");
            Console.WriteLine();
            teacherChoices(teacher);
        }

        //student
        public void studentChoices(student student)
        {
            Console.WriteLine("1- view Incoming Message");
            Console.WriteLine("2-view Grade For a Specific Course");
            Console.WriteLine("3-view Academic Record");
            Console.WriteLine("4-Logout");
            Console.WriteLine();
            Console.WriteLine("Enter your choice:");
            string choice = Console.ReadLine();
            switch (choice)
            {
                case "1":
                    viewIncomingMessage(student);
                    break;
                case "2":
                    ViewGradeForSpecificCourse(student);
                    break;
                case "3":
                    viewAcademicRecord(student);
                    break;
                case "4":
                    logOut();
                    break;
                default:
                    {
                        Console.WriteLine("Invalid input. Please enter a number between 1 and 4.");
                        studentChoices(student);
                        break;
                    }
            }
        }
     
        public void viewIncomingMessage(student student)
        {
            Console.WriteLine("*");
            Console.WriteLine("courses you are attending: ");
            student.displayCoursesID();
            Console.WriteLine();
            Console.WriteLine("enter course ID :");
            string ID = Console.ReadLine();
            Console.WriteLine();
          
            messagesList[findMessage(ID)].print();
            Console.WriteLine();
            Console.WriteLine("*");
            
            studentChoices(student);
        }
        public void ViewGradeForSpecificCourse(student student)
        {
            Console.WriteLine("*");
            Console.WriteLine("courses you are attending: ");
            student.displayCoursesID();                                                    // gettting the courses' IDs for the current student
            Console.WriteLine();
            Console.WriteLine("Please enter courseID: ");

        retry:
            try
            {
                string courseID = Console.ReadLine();
                Console.WriteLine();
                Console.WriteLine("Grade of the course: " + student.GetGrade(courseID));        // getting the grade of the course and printing it
            }
            catch (ArgumentException)
            {
                Console.WriteLine("Incorrect course ID");
                goto retry;
            }
            Console.WriteLine();
            Console.WriteLine("*");
            studentChoices(student);
        }
        public void viewAcademicRecord(student student)
        {
            Console.WriteLine("*");
            student.ViewAcademicRecord();

            Console.WriteLine("*");
            Console.WriteLine();
            studentChoices(student);
        }


        public void logOut()
        {
            save();
            loginScreen();
        }
        //Serialize
        public void save()
        {
            Serialize(studentList, "students.txt");
            Serialize(teachersList, "teachers.txt");
            Serialize(courseList, "courses.txt");
            Serialize(gradeList, "grades.txt");
            Serialize(messagesList, "messages.txt");
        }
        public static void Serialize<T>(T obj, string fileName)
        {
            FileStream fs1 = new FileStream(fileName, FileMode.Create, FileAccess.Write);
            BinaryFormatter bf1 = new BinaryFormatter();
            bf1.Serialize(fs1, obj);

            fs1.Close();

        }

      
        //getting a specific teacher from teacher list
        public teacher findTeacher(string teacherName)
        {
            for (int j = 0; j < teachersList.Count; j++)
            {
                if (teachersList[j].getName() == teacherName)
                {
                    return teachersList[j];
                }
            }
            throw new ArgumentException("teacher Name Not Found");
        }
        //getting a specific student from student list
        public student findStudent(string studentName)
        {
            for (int j = 0; j < studentList.Count; j++)
            {
                if (studentList[j].getName() == studentName)
                {
                    return studentList[j];
                }
            }
            throw new ArgumentException("Student Name Not Found");
        }
        //getting a specific course from teacher list
        public course findCourse(string courseID)
        {
            for (int j = 0; j < courseList.Count; j++)
            {
                if (courseList[j].getID() == courseID)
                {
                    return courseList[j];
                }
            }
            throw new ArgumentException("Student Name Not Found");
            
        }
        //getting an indix of a specific messageList of a course 
        public int findMessage(string courseID)
        {
           
            for (int j = 0; j < messagesList.Count; j++)
            {
                if (messagesList[j].getID() == courseID)
                {
                    return j;
                   
                }
            }

            throw new ArgumentException("course not found");
        }

    }


    internal class Program
    {
        static void Main(string[] args)
        {
            system s = new system();

            ////Raghad Majed : Administrator Functions
            ///Seba Emad:  Teacher Functions + View Full Information(Admin)
            ///Shatha Balaw:  Student Functins and User InterFace
            ///
            ///FINAL
            




        }
    }
}