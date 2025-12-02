// 01 - C# FUNDAMENTALS

// 01. VARIABLES

//// Whole numbers - used for counters and general-purpose integer values
//int totalProducts = 50;

//// Very large whole numbers - used when whole numbers are needed but value might exceed int range
//long totalWebsiteVisits = 1000000000000;

// * Single precision floating-point values when precision is not critical 
// * Common in graphics calculations when memory optimization is more important than precision
// * ~6-9 digits of precision
// */
//float playerViewDistance = 1350.75f;

// * Double precision floating-point values 
// * Used when higher precision is needed but still not critical like scientific calculations
// * ~15 digits of precision
// */
//double calculationResult = 15009090.132453849519;

// * High-precision decimal values
// * Used for financial calculations when precision is critical like bank account balances
// * ~28-29 digits of precision
// */
//decimal accountBalance = 100500.1050m;

//// Used for logical conditions, only has two valeus - true or false
//bool isUserLoggedIn = true;

//// Used for single characters
//char studentGrade = 'A';

//// Used when the type needs to be inferred
//var isRunning = false;

//// Used when the type needs to be inferred
//var itemCount = 195;



// 02. SYSTEM CONSOLE CLASS

//var username = Console.ReadLine();
//var password = Console.ReadLine();

//Console.WriteLine("User Creds:");
//Console.Write(username);
//Console.Write(password);

//Console.Clear();



// 03. EXPRESSIONS

//// Expression using additive binary operator
//int sum = 10 + 10;
//Console.WriteLine(sum);

//// Expression using additive binary operator with variables
//int firstNumber = 10;
//int secondNumber = 10;
//int variableSum = firstNumber + secondNumber;
//Console.WriteLine(variableSum);

//// Expression using logical not unary opeartor
//bool isEnabled = !false;
//Console.WriteLine(isEnabled);

//// Mixed expression using additive and multiplicative operators
//var result = 10 + 10 * 2;
//Console.WriteLine(result);



// 04. ORDER OF EVALUATION

//// Declaring a result variable to reuse in all examples
//int result;

//// Multiplication (*) has higher precedence than addition (+) - it executes first
//result = 5 + 2 * 4;
//Console.WriteLine(result); // Output: 13

//// Order changed with parentheses
//result = (5 + 2) * 4;
//Console.WriteLine(result); // Output: 28

//// Subtraction (-) has left-to-right associativity - we evaluate from left to right
//result = 10 - 5 - 2;
//Console.WriteLine(result); // Output: 3

//// Order changed with parentheses
//result = 10 - (5 - 2);
//Console.WriteLine(result); // Output: 7

//// Both division (/) and multiplication (*) have the same precedence - follow left-to-right associativity
//result = 50 / 5 * 2;
//Console.WriteLine(result); // Output: 20

//// Order changed with parentheses
//result = 50 / (5 * 2);
//Console.WriteLine(result); // Output: 5



// 05. TERNARY CONDITIONAL OPERATOR

//int testScore = 100;

//string result = testScore >= 80 ? "Pass" : "Fail";

//Console.WriteLine(result);

//int itemQuantity = 5;

//decimal discount = itemQuantity >= 5 ? 0.25m : 0.05m;

//Console.WriteLine(discount);



// 06. IF STATEMENT

//int userRole = 2;

//if (userRole == 1)
//{
//    Console.WriteLine("Guest");
//}
//else if (userRole == 2)
//{
//    Console.WriteLine("Member");
//}
//else if (userRole == 3)
//{
//    Console.WriteLine("Admin");
//}
//else
//{
//    Console.WriteLine("Unknown user type");
//}



//07. SWITCH STATEMENT

//int userRole = 2;

//switch (userRole)
//{
//    case 1:
//        Console.WriteLine("Guest");
//        break;
//    case 2:
//        Console.WriteLine("Member");
//        break;
//    case 3:
//        Console.WriteLine("Admin");
//        break;
//    default:
//        Console.WriteLine("Unknown user type");
//        break;
//}



// 08. FOR LOOP

//Console.WriteLine("--- Forward Iteration ---");
//for (int page = 1; page <= 10; page++)
//{
//    Console.WriteLine(page);
//}

//Console.WriteLine("--- Backward Iteration ---");
//for (int page = 10; page >= 1; page--)
//{
//    Console.WriteLine(page);
//}



// 09. WHILE LOOP

//var input = Console.ReadLine();
//Console.WriteLine(input);

//while (!string.IsNullOrEmpty(input))
//{
//    input = Console.ReadLine();
//    Console.WriteLine(input);
//}



// 10. DO WHILE LOOP

//var input = string.Empty;

//do
//{
//    input = Console.ReadLine();
//    Console.WriteLine(input);

//} while (!string.IsNullOrEmpty(input));



// 11. BREAK

//for (int page = 1; page <= 10; page++)
//{
//    if (page == 5)
//    {
//        break;
//    }

//    Console.WriteLine(page);
//}



// 12. CONTINUE

//for (int page = 1; page <= 10; page++)
//{
//    if (page == 5)
//    {
//        continue;
//    }

//    Console.WriteLine(page);
//}

//-----------------------------

// 02 - OOP FUNDAMENTALS

// 01. CLASS & OBJECTS

//Employee employee1 = new();
//// You can also instantiate this way, but unless you have a good reason to do so use target-typed new expression
//// Employee employee1 = new Employee();
//// var employee1 = new Employee();

//// You can instantiate many instances of a class, I am just instantiating one more to keep things simple
//Employee employee2 = new();

//// Create an empty class with default access modifier, no modifiers and no class members
//class Employee
//{
//    // Class body
//}



// 02. FIELDS

//// Instantiate first Person object
//Person person1 = new()
//{
//    name = "SomePerson1"
//    // _ssn = "abc123" // Cannot access _ssn, it is a private field
//};
//Console.WriteLine($"Person 1 name: {person1.name}");

//// Instantiate second Person object
//Person person2 = new()
//{
//    name = "SomePerson2",
//    // _ssn = "abc456"; // Cannot access _ssn, it is a private field
//};
//Console.WriteLine($"Person 2 name: {person2.name}");

//class Person
//{
//    public string name = string.Empty;

//    private string _ssn = string.Empty; // Cannot access or modify a private field anywhere else except the class itself

//}



// 03. PROPERTIES

//Bus bus = new() { Capacity = 50 };

//Console.WriteLine(bus.Name);
//bus.Name = "Some Bus Name";
//Console.WriteLine(bus.Name);
//bus.Name = string.Empty;
//Console.WriteLine(bus.Name);
//bus.Operator = "Some Operator";
//Console.WriteLine(bus.Operator);
//bus.Operator = "Another Operator";
//Console.WriteLine(bus.Operator);
//// bus.Capacity = 100; // Cannot modify Capacity property because it is immutable
//Console.WriteLine(bus.Capacity);
//// bus.Manufacturer = "Another Bus Company"; // Cannot modify Manufacturer because it is a read-only auto-property
//Console.WriteLine(bus.Manufacturer);

//class Bus
//{
//    private string _name = "Default Bus";

//    public string Name
//    {
//        get { return _name; }
//        set { _name = string.IsNullOrWhiteSpace(value) ? _name : value; }
//    }

//    // Auto-property with get and set accessors 
//    public string Operator { get; set; } = string.Empty;

//    // Auto-property with get and init accessors
//    public int Capacity { get; init; }

//    // Read-only auto-property being initialized with a value
//    public string Manufacturer { get; } = "Global Bus Company";
//}



// 04. METHODS

//CloudProvider someCloudProvider = new();

//Console.WriteLine("--- SaaS ---");
//someCloudProvider.ProvideSaaS("Web App");

//Console.WriteLine("--- SaaS ---");
//someCloudProvider.ProvideSaaS("Mobile App");

//Console.WriteLine("--- PaaS ---");
//someCloudProvider.ProvidePaaS("Data Management");

//Console.WriteLine("--- IaaS ---");
//someCloudProvider.ProvideIaaS("Lift-And-Shift Migration");

//class CloudProvider
//{
//    public void ProvideSaaS(string config)
//    {
//        Console.WriteLine($"Providing a {config}");
//        ProvidePaaS(config);
//    }

//    public void ProvidePaaS(string config)
//    {
//        Console.WriteLine($"Providing a platform for {config}");
//        ProvideIaaS(config);
//    }

//    public void ProvideIaaS(string config)
//    {
//        Console.WriteLine($"Providing an infra for {config}");
//        ProvideHardware();
//    }

//    private void ProvideHardware()
//    {
//        Console.WriteLine("Providing hardware");
//    }
//}



// 05. CONSTRUCTOR

//Robot robot1 = new();
//Console.WriteLine($"Robot 1: {robot1.Description}, {robot1.Map}");

//Robot robot2 = new("New Robot", "New Map");
//Console.WriteLine($"Robot 2: {robot2.Description}, {robot2.Map}");

//class Robot
//{
//    public string Description { get; set; }

//    public string Map { get; set; }

//    public Robot()
//    {
//        Description = "Default Robot";
//        Map = string.Empty;
//    }

//    public Robot(string description, string map)
//    {
//        Description = description;
//        Map = map;
//    }
//}

// 06. THIS KEYWORD

//Smartphone phone1 = new();
//Console.WriteLine($"Phone 1: {phone1.Model}, {phone1.Color}, {phone1.StorageCapacity}GB");

//Smartphone phone2 = new("Pro");
//Console.WriteLine($"Phone 2: {phone2.Model}, {phone2.Color}, {phone2.StorageCapacity}GB");

//Smartphone phone3 = new("Pro", "Silver");
//Console.WriteLine($"Phone 3: {phone3.Model}, {phone3.Color}, {phone3.StorageCapacity}GB");

//Smartphone phone4 = new("Pro", "Silver", 512);
//Console.WriteLine($"Phone 4: {phone4.Model}, {phone4.Color}, {phone4.StorageCapacity}GB");


//class Smartphone
//{
//    public string Model { get; init; }

//    public string Color { get; init; }

//    public int StorageCapacity { get; init; }

//    public Smartphone() : this("standard")
//    {

//    }

//    public Smartphone(string model) : this(model, "White")
//    {

//    }

//    public Smartphone(string model, string color) : this(model, color, 64)
//    {

//    }

//    public Smartphone(string model, string color, int storageCapacity)
//    {
//        Model = model;
//        Color = color;
//        StorageCapacity = storageCapacity;
//    }
//}



// 07. PRIMARY CONSTRUCTOR

//Robot robot1 = new();
//Console.WriteLine($"Robot1: {robot1.Description}, {robot1.Map}");

//Robot robot2 = new("New Robot", "New Map");
//Console.WriteLine($"Robot2: {robot2.Description}, {robot2.Map}");

//class Robot(string description, string map)
//{
//    public Robot() : this("Default Robot", string.Empty) { }

//    public string Description { get; set; } = description;

//    public string Map { get; set; } = map;
//}




// 08. EXPRESSION-BODIED MEMBERS

//SomeClass someClass = new();
//Console.WriteLine(someClass.SomeProperty);
//someClass.SomeProperty = "New Value";
//Console.WriteLine(someClass.SomeProperty);
//Console.WriteLine(someClass.SomeReadOnlyProperty);
//Console.WriteLine(someClass.SomeMethod("New Param Value"));

//class SomeClass
//{
//    public SomeClass() => SomeProperty = "Default Value";

//    private string _someField = string.Empty;

//    public string SomeProperty
//    {
//        get => _someField;
//        set => _someField = value;
//    }

//    public string SomeReadOnlyProperty => "Default ReadOnly Value";

//    public string SomeMethod(string someParam) => $"Proprety: {SomeReadOnlyProperty}, Param: {someParam}";
//}



// 09. FIELD-BACKED PROPERTIES

//SomeClass someObject = new();
//Console.WriteLine(someObject.SomeProperty);
//someObject.SomeProperty = string.Empty;     // empty string is not valid, so it will print the previous value: "Some Value"
//Console.WriteLine(someObject.SomeProperty);
//someObject.SomeProperty = "Another Value";
//Console.WriteLine(someObject.SomeProperty);
//Console.WriteLine(someObject.SomeComputedProperty);

//class SomeClass
//{
//    //private string _someBackingField;

//    //public SomeClass() => _someBackingField = "Some Value";

//    public SomeClass() => SomeProperty = "Some Value";

//    public string SomeProperty
//    {
//        //get => _someBackingField;
//        //set => _someBackingField = string.IsNullOrWhiteSpace(value) ? _someBackingField : value;

//        get;
//        set => field = string.IsNullOrWhiteSpace(value) ? field : value;
//    }

//    private string _someField = "Some Value";

//    private string _anotherField = "Another Value";

//    public string SomeComputedProperty => $"{_someField} {_anotherField}";
//}



// 10. REQUIRED MODIFIER

//Product product1 = new()
//{
//    Title = "Laptop",
//    Price = 1050.55m,
//    Category = "Technology"
//};
//Console.WriteLine($"Product 1: {product1.Title}, ${product1.Price}, {product1.Category}");

//Product product2 = new()
//{
//    Title = "Battery Pack",
//    Price = 15.99m,
//};
//Console.WriteLine($"Product 2: {product2.Title}, ${product2.Price}, {product2.Category}");

//class Product
//{
//    public required string Title { get; set; }

//    public required decimal Price { get; init; }

//    public string Category { get; set; } = "Default";
//}



// 11. STATIC MODIFIER

//ConsoleLogger.LogInfo("This is just a message");
//ConsoleLogger.LogWarning("Might not be able to process the file");
//ConsoleLogger.LogError("Application stopped working");

//static class ConsoleLogger
//{
//    public static void LogInfo(string message) => Console.WriteLine($"[INFO] {message}");

//    public static void LogWarning(string message) => Console.WriteLine($"[WARNING] {message}!");

//    public static void LogError(string message) => Console.WriteLine($"[ERROR] {message}!!!");
//}



// 12. READONLY VS CONST MODIFIERS

//SomeDependency dependency = new();
//SomeClass someClass = new(dependency);

//someClass.SomeMethod();
//someClass.PrintLocalConstant();

//Console.WriteLine($"Const Field Value: {SomeClass.SomeConstant}");
//Console.WriteLine($"Static ReadOnly Field Value: {SomeClass.SomeUniqueId}");

//class SomeClass
//{
//    public const string SomeConstant = "Constant Value";

//    public static readonly Guid SomeUniqueId = Guid.NewGuid();

//    private readonly SomeDependency _dependency;

//    public SomeClass(SomeDependency dependency) => _dependency = dependency;

//    public void SomeMethod() => _dependency.DoWork();

//    public void PrintLocalConstant()
//    {
//        const string SomeValue = "Some Text";
//        Console.WriteLine($"Local Constant Value: {SomeValue}");
//    }
//}

//class SomeDependency
//{
//    public void DoWork() => Console.WriteLine("Work Completed");
//}

//-----------------------------

// 03 - OOP ADVANCED

// 01. BASE & DERIVED CLASSES

//Student student = new("John", "Doe", 3.5m);
//Teacher teacher = new("Mark", "Doe", "Computer Science");

//Console.WriteLine(student.GPA);
//Console.WriteLine(teacher.Department);

//// Student class is using inherited class members from the base class SchoolMember.

//Console.WriteLine($"Before: {student.FirstName} {student.LastName}");
//student.SetInfo("James", "Smith");
//Console.WriteLine($"After: {student.FirstName} {student.LastName}");

//student.SetGPA(4);
//Console.WriteLine(student.GPA);

//teacher.SetDepartment("Biology");
//Console.WriteLine(teacher.Department);

//class SchoolMember
//{
//    public string FirstName { get; private set; }
//    public string LastName { get; private set; }

//    protected SchoolMember(string firstName, string lastName)
//    {
//        FirstName = firstName; 
//        LastName = lastName;
//    }

//    public void SetInfo(string firstName, string lastName)
//    {
//        FirstName = firstName;
//        LastName = lastName;
//    }
//}

//class Student(string firstName, string lastName, decimal gpa) : SchoolMember(firstName, lastName)
//{
//    public decimal GPA { get; private set; } = gpa;

//    public void SetGPA(decimal gpa) => GPA = gpa;
//}

//class Teacher(string firstName, string lastName, string department) : SchoolMember(firstName,lastName)
//{
//    public string Department { get; private set; } = department;

//    public void SetDepartment(string department) => Department = department;
//}



// 02. UPCASTING & DOWNCASTING

//// Upcasting
//SchoolMember schoolMember1 = new Student("John", "Doe", 3.5m);
//SchoolMember schoolMember2 = new Teacher("Mark", "Doe", "Computer Science");

//// You cannot access derived class members from the base class
//// Console.WriteLine(schoolMember1.GPA); 
//// Console.WriteLine(schoolMember2.Department);

//// Downcasting
//Student student = (Student)schoolMember1;
//Teacher teacher = (Teacher)schoolMember2;
//// Teacher teacher = (Teacher)schoolMember1; // Will fail - Unable to cast object of type 'Student' to type 'Teacher'

//// You can access base class members from the derived class
//Console.WriteLine($"Student: {student.FirstName} {student.LastName}");
//Console.WriteLine($"Teacher: {teacher.FirstName} {teacher.LastName}");

//class SchoolMember
//{
//    public string FirstName { get; init; }

//    public string LastName { get; init; }

//    protected SchoolMember(string firstName, string lastName)
//    {
//        FirstName = firstName;
//        LastName = lastName;
//    }
//}

//class Student(string firstName, string lastName, decimal gpa) : SchoolMember(firstName, lastName)
//{
//    public decimal GPA { get; init; } = gpa;
//}

//class Teacher(string firstName, string lastName, string department) : SchoolMember(firstName, lastName)
//{
//    public string Department { get; init; } = department;
//}



// 03. VIRTUAL MODIFIER

//SchoolMember schoolMember1 = new Student("John", "Doe", 3.5m);
//SchoolMember schoolMember2 = new Teacher("Mark", "Doe", "Computer Science");

//DisplaySchoolMemberInfo(schoolMember1);
//DisplaySchoolMemberInfo(schoolMember2);

//void DisplaySchoolMemberInfo(SchoolMember schoolMember) => Console.WriteLine(schoolMember.GetInfo());

//class SchoolMember
//{
//    private string _firstName;

//    private string _lastName;

//    protected SchoolMember(string firstName, string lastName)
//    {
//        _firstName = firstName;
//        _lastName = lastName;
//    }

//    public virtual string GetInfo() => $"{_firstName} {_lastName}";
//}

//class Student(string firstName, string lastName, decimal gpa) : SchoolMember(firstName, lastName)
//{
//    private decimal _gpa = gpa;

//    public override string GetInfo() => $"{base.GetInfo()} {_gpa}";
//}

//class Teacher(string firstName, string lastName, string department) : SchoolMember(firstName, lastName)
//{
//    private string _department = department;

//    public override string GetInfo() => $"{base.GetInfo()} {_department}";
//}



// 04. ABSTRACT MODIFIER

//SchoolMember schoolMember1 = new Student();
//SchoolMember schoolMember2 = new Teacher();
//// Cannot instantiate an abstract class
//// SchoolMember schoolMember = new();

//DisplaySchoolMemberParticipation(schoolMember1);
//DisplaySchoolMemberParticipation(schoolMember2);

//void DisplaySchoolMemberParticipation(SchoolMember schoolMember)
//{
//    Console.WriteLine(schoolMember.ToString());
//    schoolMember.Participate();
//}

//abstract class SchoolMember
//{
//    // Example of abstraction - we just know that a school member (teacher or student) participates but don't know how
//    public abstract void Participate();
//}

//class Student() : SchoolMember
//{
//    public override void Participate()
//    {
//        /* 
//        * Example of encapsulation using access modifiers - here we define how Student participates 
//        * but we use private access modifiers in order to hide implementation details 
//        */
//        TakeNotes();
//        CompleteHomework();
//        ApplyFeedback();
//    }

//    private void TakeNotes() => Console.WriteLine("Taking notes");

//    private void CompleteHomework() => Console.WriteLine("Completing homework");

//    private void ApplyFeedback() => Console.WriteLine("Applying feedback");
//}

//class Teacher() : SchoolMember
//{
//    public override void Participate()
//    {
//        /* 
//        * Example of encapsulation using access modifiers - here we define how Teacher participates 
//        * but we use private access modifiers in order to hide implementation details
//        */
//        TeachMaterial();
//        AssignHomework();
//        ProvideFeedback();
//    }

//    private void TeachMaterial() => Console.WriteLine("Teaching material");

//    private void AssignHomework() => Console.WriteLine("Assigning homework");

//    private void ProvideFeedback() => Console.WriteLine("Providing feedback");
//}



// 05. METHOD OVERLOADING

//CourseRepository courseRepository = new();
//RegistrationSystem registrationSystem = new(courseRepository);

//Student newStudent = new("John", "Doe");

//var registration1 = registrationSystem.Register(newStudent, 1);
//var registration2 = registrationSystem.Register(newStudent, "ABC123");
//var registration3 = registrationSystem.Register(newStudent, 1, "I don't have all prerequisities, but comfortable with the curriculum");
//var registration4 = registrationSystem.Register(newStudent, "CompSci101", 10);

//Console.WriteLine(registration1);
//Console.WriteLine(registration2);
//Console.WriteLine(registration3);
//Console.WriteLine(registration4);

//class RegistrationSystem(CourseRepository courseRepository)
//{
//    private readonly CourseRepository _courseRepository = courseRepository;

//    public string Register(Student student, string enrollmentToken)
//    {
//        var courseId = _courseRepository.FindCourseId(enrollmentToken);
//        if(courseId == -1)
//        {
//            // In real-world you would throw an exception, return an error result and/or log
//        }

//        return $"{Register(student, courseId)} | Enrollment Token ({enrollmentToken})";
//    }

//    public string Register(Student student, int courseId, string note)
//        => $"{Register(student, courseId)} | Note ({note})";

//    public string Register(Student student, string courseName, int instructorId)
//    {
//        var courseId = _courseRepository.FindCourseId(courseName, instructorId);
//        if(courseId == -1)
//        {
//            // In real-world you would throw an exception, return an error result and/or log
//        }

//        return $"{Register(student, courseId)} | Course Name ({courseName}) | Instructor ID ({instructorId})";
//    }

//    public string Register(Student student, int courseId) 
//        => $"Registering {student.FirstName} {student.LastName} for CourseId ({courseId})";
//}

//class Student(string firstName, string lastName)
//{
//    public string FirstName { get; init; } = firstName;
//    public string LastName { get; init; } = lastName;
//}

//// adjusted functionality due to no database connection to search for ID.
//class CourseRepository
//{
//    public int FindCourseId(string enrollmentToken) 
//        => enrollmentToken.Equals("ABC123") ? 1 : -1;

//    public int FindCourseId(string courseName, int instructorId) 
//        => courseName.Equals("CompSci101") && instructorId == 10 ? 1 : -1;
//}




// 06. INTERFACES

//IPayable worker1 = new Teacher();
//IPayable worker2 = new Photographer();
//IPayable worker3 = new Electrician();

//ProcessPayment(worker1);
//ProcessPayment(worker2);
//ProcessPayment(worker3);

//void ProcessPayment(IPayable worker) => worker.RequestPayment();

//interface IPayable
//{
//    void RequestPayment();
//}

//abstract class SchoolMember
//{
//    public abstract void Participate();
//}

//class Student : SchoolMember
//{
//    public override void Participate() => Console.WriteLine("Completing homework and taking notes");
//}

//class Teacher : SchoolMember, IPayable
//{
//    public override void Participate() => Console.WriteLine("Assigning homework and providing notes");

//    public void RequestPayment() => Console.WriteLine("Teacher has received payment");
//}

//abstract class ExternalkServiceProvider
//{
//    public abstract void ProvideService();
//}

//class Photographer : ExternalkServiceProvider, IPayable
//{
//    public override void ProvideService() => Console.WriteLine("Taking photos");

//    public void RequestPayment() => Console.WriteLine("Photographer has received payment");
//}

//class Electrician : ExternalkServiceProvider, IPayable
//{
//    public override void ProvideService() => Console.WriteLine("Fixing electricity");

//    public void RequestPayment() => Console.WriteLine("Electrician has received payment");
//}



// 07. IS OPERATOR

//SchoolMember schoolMember1 = new Student("John", "Doe", 3.5m);
//SchoolMember schoolMember2 = new Teacher("Mark", "Doe", "Computer Science");

//ProcessExtension(schoolMember1);
//ProcessExtension(schoolMember2);

//void ProcessExtension(SchoolMember schoolMember)
//{
//    if (schoolMember is Student s)
//    {
//        Console.WriteLine($"{s.FirstName} {s.LastName} has a GPA of {s.GPA}");
//        s.RequestExtension();
//    }
//    else if (schoolMember is Teacher t)
//    {
//        Console.WriteLine($"{t.FirstName} {t.LastName} works in the {t.Department} department");
//        t.ApproveExtension();
//    }
//}

//abstract class SchoolMember
//{
//    public string FirstName { get; init; }

//    public string LastName { get; init; }

//    protected SchoolMember(string firstName, string lastName)
//    {
//        FirstName = firstName; 
//        LastName = lastName;
//    }
//}

//class Student(string firstName, string lastName, decimal gpa) : SchoolMember(firstName, lastName)
//{
//    public decimal GPA { get; init; } = gpa;

//    public void RequestExtension() => Console.WriteLine("Requesting extension");
//}

//class Teacher(string firstName, string lastName, string department) : SchoolMember(firstName, lastName)
//{
//    public string Department { get; init; } = department;

//    public void ApproveExtension() => Console.WriteLine("Approving extension");
//}


//-----------------------------

// 04 - STRUCTS & ENUMS

// 01. STRUCTS





// 02. READONLY STRUCTS

// 03. WITH EXPRESSION

// 04. EXPLICIT PARAMETERLESS CONSTRUCTOR

// 05. AUTO-DEFAULT STRUCTS

// 06. PRIMARY CONSTRUCTOR

// 07. PRIMITIVES AS STRUCTS

// 08. ENUMS

//-----------------------------

// 05 - TYPE BEHAVIOR & STORAGE

// 01. SYSTEM.OBJECT CLASS

// 02. VALUE VS REFERENCE SEMANTICS

// 03. REF VS OUT VS IN MODIFIERS

// 04. BOXING VS UNBOXING

//-----------------------------

// 06 - NULL SAFETY

// 01. NULLABLE VALUE TYPES

// 02. NULLABLE REFERENCE TYPES

// 03. NULL-COALESCING OPERATOR

// 04. NULL-COALESCING ASSIGNMENT OPERATOR

// 05. NULL-CONDITIONAL OPERATOR

// 06. NULL-CONDITIONAL ASSIGNMENT OPERATOR

//-----------------------------

// 07 - CS FUNDAMENTALS

// 01. BIG O NOTATION

//-----------------------------

// 08 - ARRAYS

// 01. ARRAY STRUCTURE

// 02. ARRAY ITERATION

// 03. SPREAD ELEMENTS

// 04. MULTIDIMENSIONAL ARRAYS

// 05. JAGGED ARRAYS

// 06. ARRAY OPERATIONS

//-----------------------------

// 09 - STRINGS

// 01. STRING STRUCTURE

// 02. ESCAPE SEQUENCES

// 03. VERBATIM STRING LITERALS

// 04. RAW STRING LITERALS

// 05. STRING BUILDER

// 06. STRING OPERATIONS