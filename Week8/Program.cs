using Variant2;

Console.WriteLine("Value type demo (struct):");

Point p1 = new Point { X = 1, Y = 2 };
Point p2 = p1;

p2.X = 10;

Console.WriteLine("p1:");
p1.Print();

Console.WriteLine("p2:");
p2.Print();

Console.WriteLine();

Console.WriteLine("Reference type demo (class):");

PointRef r1 = new PointRef { X = 1, Y = 2 };
PointRef r2 = r1;

r2.X = 10;

Console.WriteLine("r1:");
r1.Print();

Console.WriteLine("r2:");
r2.Print();

Console.WriteLine();

BoxingTester.Test();

Console.WriteLine();
Console.WriteLine("Explanation:");
Console.WriteLine("Point is a struct, so p2 is a copy of p1.");
Console.WriteLine("PointRef is a class, so r2 references the same object as r1.");
Console.WriteLine("Boxing converts a value type into object.");
Console.WriteLine("Unboxing converts object back to the value type.");