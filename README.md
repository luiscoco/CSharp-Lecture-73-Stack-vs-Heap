# Lecture 73: Stack vs Heap

This folder contains 12 beginner-friendly .NET 10 console applications that teach the difference between stack memory, heap memory, value types, reference types, method calls, and garbage collection.

Each project is intentionally simple and uses clear console output so a student can run the app and immediately connect the code to the memory concept being demonstrated.

## Projects Included

| Project | Main Idea |
| --- | --- |
| `StackValueTypesDemo` | Value types copy their actual value |
| `HeapReferenceTypesDemo` | Reference variables can point to the same object |
| `ValueVsReferenceComparison` | Side-by-side comparison of value copy vs reference copy |
| `ValueTypeMethodDemo` | Passing a value type to a method copies the value |
| `ReferenceTypeMethodDemo` | Passing a reference type copies the reference |
| `ReferenceReassignmentDemo` | Reassigning a parameter is not the same as modifying the object |
| `ArrayHeapDemo` | Arrays are reference types and usually live on the heap |
| `StringMemoryDemo` | Strings are reference types, but immutable |
| `SmallVsLargeMemoryDemo` | A small local reference can point to a much larger heap object |
| `GarbageCollectionIntroDemo` | Heap objects become eligible for collection when no references remain |
| `StackFrameDemo` | Each method call gets its own stack frame |
| `MiniMemoryLab` | Interactive menu that combines several memory concepts |

## How To Run A Project

Open a terminal in this folder and run one of the projects with:

```powershell
dotnet run --project .\StackValueTypesDemo\StackValueTypesDemo.csproj
```

Replace the project path with any of the other project folders to run a different demo.

---

## 1. StackValueTypesDemo

File: [Program.cs](./StackValueTypesDemo/Program.cs)

### What this project teaches

This project shows that value types such as `int`, `double`, and `bool` store their data directly. When one value type variable is assigned to another, the value itself is copied.

### Key code snippet

```csharp
int firstNumber = 25;
int secondNumber = firstNumber;

secondNumber = 99;
```

### Snippet explanation

- `secondNumber = firstNumber;` copies the value `25`.
- After that assignment, `firstNumber` and `secondNumber` are independent variables.
- Changing `secondNumber` to `99` does not change `firstNumber`.
- This is the core behavior students should remember for value types.

### What to observe when running it

The console output shows the numbers before and after the change so students can see that only the copied variable changed.

---

## 2. HeapReferenceTypesDemo

File: [Program.cs](./HeapReferenceTypesDemo/Program.cs)

### What this project teaches

This project shows that reference type variables do not usually contain the full object. Instead, they contain a reference to an object that lives on the heap.

### Key code snippet

```csharp
Person firstPerson = new Person { Name = "Ava", Age = 30 };
Person secondPerson = firstPerson;

secondPerson.Name = "Ava Johnson";
secondPerson.Age = 31;
```

### Snippet explanation

- `firstPerson` refers to a `Person` object.
- `secondPerson = firstPerson;` copies the reference, not the whole object.
- Both variables point to the same `Person` instance.
- Updating the object through `secondPerson` is visible through `firstPerson` too.

### What to observe when running it

The before-and-after output from both variables shows the same updated object state.

---

## 3. ValueVsReferenceComparison

File: [Program.cs](./ValueVsReferenceComparison/Program.cs)

### What this project teaches

This project contrasts value copying and reference copying in the same program, so students can compare both mental models side by side.

### Key code snippet

```csharp
int originalNumber = 15;
int copiedNumber = originalNumber;
copiedNumber = 45;

Car firstCar = new Car { Brand = "Toyota", Year = 2020 };
Car secondCar = firstCar;
secondCar.Year = 2025;
```

### Snippet explanation

- In the `int` example, the value is copied, so later changes stay independent.
- In the `Car` example, the reference is copied, so both variables share the same heap object.
- This is useful for showing that the assignment operator can mean different things depending on the type.

### What to observe when running it

The console prints a separator between the two demos and then shows that the `int` behaves independently while the `Car` behaves as shared state.

---

## 4. ValueTypeMethodDemo

File: [Program.cs](./ValueTypeMethodDemo/Program.cs)

### What this project teaches

This project shows pass-by-value with value types. The method receives its own copy of the number.

### Key code snippet

```csharp
int score = 75;
TryToChangeScore(score);

static void TryToChangeScore(int score)
{
    score = 100;
}
```

### Snippet explanation

- `Main` has a variable named `score`.
- Calling `TryToChangeScore(score)` passes a copy of that value.
- Inside the method, the local parameter named `score` is a different variable.
- Changing it inside the method does not affect the original variable in `Main`.

### What to observe when running it

The program prints the value before the call, inside the method, and after the call so students can see that the original stays `75`.

---

## 5. ReferenceTypeMethodDemo

File: [Program.cs](./ReferenceTypeMethodDemo/Program.cs)

### What this project teaches

This project explains that when a reference type is passed to a method, the reference is copied, but both references still point to the same object.

### Key code snippet

```csharp
Product product = new Product { Name = "Notebook", Price = 49.99m };
UpdateProduct(product);

static void UpdateProduct(Product product)
{
    product.Price = 39.99m;
}
```

### Snippet explanation

- The `Product` object lives on the heap.
- The method receives a copy of the reference to that same object.
- Because both references point to one shared object, changing a property in the method changes what `Main` sees too.

### What to observe when running it

The object state changes inside the method and remains changed after the method returns.

---

## 6. ReferenceReassignmentDemo

File: [Program.cs](./ReferenceReassignmentDemo/Program.cs)

### What this project teaches

This project covers an important subtle point: modifying an object is different from reassigning a local parameter to a new object.

### Key code snippet

```csharp
static void ModifyExistingStudent(Student student)
{
    student.Grade = "A";
}

static void ReassignStudent(Student student)
{
    student = new Student { Name = "Maya", Grade = "A+" };
}
```

### Snippet explanation

- `ModifyExistingStudent` changes the object that both references point to.
- `ReassignStudent` does not change the original object in `Main`.
- Instead, it only makes the local parameter point to a new object.
- That reassignment is local to the method unless `ref` is used.

### What to observe when running it

After the first method call, the grade changed in `Main`. After the second method call, `Main` still points to the original student.

---

## 7. ArrayHeapDemo

File: [Program.cs](./ArrayHeapDemo/Program.cs)

### What this project teaches

This project shows that arrays are reference types. Two variables can refer to the same array object.

### Key code snippet

```csharp
int[] firstArray = { 10, 20, 30, 40 };
int[] secondArray = firstArray;

secondArray[1] = 99;
```

### Snippet explanation

- `firstArray` refers to an array object.
- `secondArray = firstArray;` copies the reference.
- Both variables now refer to the same array.
- Changing an element through one variable changes the shared array object.

### What to observe when running it

Both printed arrays show the updated value `99`, proving that the array object is shared.

---

## 8. StringMemoryDemo

File: [Program.cs](./StringMemoryDemo/Program.cs)

### What this project teaches

This project explains why strings are often confusing to beginners. A string is a reference type, but it is immutable.

### Key code snippet

```csharp
string firstText = "Memory matters";
string secondText = firstText;

secondText = "Strings are immutable";
```

### Snippet explanation

- At first, both variables refer to the same string value.
- Reassigning `secondText` does not change the original string.
- Instead, `secondText` now refers to different text.
- This feels different from many other reference types because strings cannot be modified in place.

### What to observe when running it

After reassignment, `firstText` still contains the original text while `secondText` points to new text.

---

## 9. SmallVsLargeMemoryDemo

File: [Program.cs](./SmallVsLargeMemoryDemo/Program.cs)

### What this project teaches

This project helps students reason conceptually about memory size. A local reference variable can be small even when the object it points to is much larger.

### Key code snippet

```csharp
int studentCount = 28;
double classAverage = 87.4;

LargeReport report = new LargeReport
{
    Title = "Annual Sales Report",
    MonthlyTotals = new int[5000]
};
```

### Snippet explanation

- `studentCount` and `classAverage` are small local value variables.
- `report` is a local reference variable.
- The `LargeReport` object and its large `MonthlyTotals` array live on the heap.
- This helps students separate the size of the reference from the size of the object being referenced.

### What to observe when running it

The console explains that `report` is only the local reference, while the full object and array represent the larger heap allocation.

---

## 10. GarbageCollectionIntroDemo

File: [Program.cs](./GarbageCollectionIntroDemo/Program.cs)

### What this project teaches

This project introduces the idea that heap objects become eligible for garbage collection when they are no longer referenced.

### Key code snippet

```csharp
FileDocument? documentB = new FileDocument { Title = "Budget.xlsx" };
documentB = null;

documentC = new FileDocument { Title = "FinalNotes.txt" };
```

### Snippet explanation

- When `documentB` is set to `null`, the variable stops referencing that object.
- If nothing else references it, the object is eligible for collection.
- When `documentC` is reassigned, its old object may also become eligible.
- The program intentionally does not claim exactly when the garbage collector will run.

### What to observe when running it

The output explains the phrase "eligible for collection" and emphasizes that cleanup is decided later by the runtime.

---

## 11. StackFrameDemo

File: [Program.cs](./StackFrameDemo/Program.cs)

### What this project teaches

This project introduces stack frames by using nested method calls: `Main`, `MethodA`, and `MethodB`.

### Key code snippet

```csharp
static void Main()
{
    MethodA();
}

static void MethodA()
{
    MethodB();
}
```

### Snippet explanation

- Calling a method creates a new stack frame for that method.
- Each stack frame has its own local variables.
- `Main`, `MethodA`, and `MethodB` all have different locals.
- When a method returns, its stack frame is removed.

### What to observe when running it

The console shows when execution enters and exits each method so students can connect nested calls to nested stack frames.

---

## 12. MiniMemoryLab

File: [Program.cs](./MiniMemoryLab/Program.cs)

### What this project teaches

This project combines several ideas into one interactive lab. Students choose a demo from a menu and then see a guided explanation.

### Key code snippet

```csharp
Console.WriteLine("1. Value type copy demo");
Console.WriteLine("2. Reference type copy demo");
Console.WriteLine("3. Array reference demo");
Console.WriteLine("4. Method parameter demo");

string? choice = Console.ReadLine();
```

### Snippet explanation

- The menu allows students to explore one memory concept at a time.
- Each option runs a separate method with its own focused example.
- This design makes the project feel like a small practice lab instead of a single one-shot demo.

### What to observe when running it

After each selection, the program explains what happened in memory and ends with a final reminder section: `What you should remember about stack vs heap`.

---

## Suggested Learning Order

For a student new to the topic, this order works well:

1. `StackValueTypesDemo`
2. `HeapReferenceTypesDemo`
3. `ValueVsReferenceComparison`
4. `ValueTypeMethodDemo`
5. `ReferenceTypeMethodDemo`
6. `ReferenceReassignmentDemo`
7. `ArrayHeapDemo`
8. `StringMemoryDemo`
9. `SmallVsLargeMemoryDemo`
10. `GarbageCollectionIntroDemo`
11. `StackFrameDemo`
12. `MiniMemoryLab`

## Core Takeaway

The most important beginner idea is this:

- Value types usually copy the actual data.
- Reference types usually copy a reference to an object.
- Methods get their own local variables and stack frames.
- Heap objects can be shared by multiple references.
- Heap objects become eligible for garbage collection when nothing references them anymore.

