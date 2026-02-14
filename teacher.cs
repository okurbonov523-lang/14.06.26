//---------------<Task 1>---------//

// class Teacher
// {
//     string fullName = "";
//     string subject = "";
//     int experience;

//     public Teacher()
//     {

//     }

//     public Teacher (string name, string subject)
//     {
//         fullName = name;
//         this.subject = subject;
//     }

//     public Teacher (string name, string subject, int experience)
//     {
//         fullName = name;
//         this.subject = subject;
//         this.experience = experience;
//     }

//     public string Teach()
//     {
//         return $"{fullName} teaching {subject}";
//     }

//     public void SetExperience(int years)
//     {
//         experience = years;
//     }

//     public int GetExperience()
//     {
//         return experience;
//     }
// }

//-----------<Task 2>----------//

// class Student
// {
//     string _fullName="";
//     int _age;
//     int _grade;

//     public Student(){

//     }

//     public Student(string fullName, int age)
//     {
//         _fullName = fullName;
//         _age = age;
//     }

//     public Student(string fullName, int age, int grade)
//     {
//         _fullName = fullName;
//         _age = age;
//         _grade = grade;
//     }

//     public string Study()
//     {
//         return $"{_fullName} is studing.";
//     }

//     public void SetGrade(int newGrade)
//     {
//         _grade = newGrade;
//     }

//     public int GetGrade()
//     {
//         return _grade;
//     }

//     public string GetInfo()
//     {
//         return $"{_fullName} {_age} {_grade}";
//     }
// }


//----------<Task3>--------//

// class Doctor
// {
//     string _fullName;
//     string _specialty;
//     int _expeirence;
//     string _patienName;


//     public Doctor(){

//     }

//     public Doctor(string fullName, string specialty)
//     {
//         _fullName = fullName;
//         _specialty = specialty;
        
//     }

//     public Doctor(string fullName, string specialty, int expeirence, string patientName)
//     {
//         _fullName = fullName;
//         _specialty = specialty;
//         _expeirence = expeirence;
//         _patienName = patientName;
       
//     }


    
//     public string GetInfo()
//     {
//         return @$"Doctor's Name: {_fullName}
// Medical Specialty: {_specialty}
// Years of Experience: {_expeirence}
// {_fullName} is treating a patient named {_patienName}.
// {_fullName} is performing a medical examination on {_patienName}.
// {_fullName} prescribes Antibiotics for James Brown.";
//     }

// }



// ----------------------------hometask------------------ \\


//-----------(Task 1)-----------//

// class Rectangle
// {
//     public int width;
//     public int height;
//     public string color;
//     public int GetArea()
//     {
//         return width * height;
//     }

//     public int GetPerimeter()
//     {
//         return (width + height) * 2;
//     }
// }


//----------------<<<Task 2>>>-------------//

// class User
// {
//     public string FirstName;
//     public string LastName;
//     public string Username;
//     public string Password;
//     public bool IsLoggedIn;

//     public void Login(string username, string password)
//     {
//         if(username == password)
//         {
//             System.Console.WriteLine("User logged in successfully");

//             this.Username = username;
//             this.Password = password;
//             IsLoggedIn = true; 
//             return;
//         }

//         else
//         {
//             System.Console.WriteLine("Your password or username is incorrect");

//             IsLoggedIn = false;
//             return;
//         }
//     }

//     public string GetFullInfo()
//     {
//         return $"{FirstName} {LastName} - {IsLoggedIn}";
//     }
// }