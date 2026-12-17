#!/usr/bin/env dotnet
/*
 * What differs value type from reference type is not the where they are stored but there copy semantics.
 * value types are copy by value and reference types copy by reference.
 */

TestType c1 = new TestType
{
    Number = 1,
    Name = "Name"
};
Console.WriteLine("Records Structs");
Console.WriteLine($"C1: {c1}");
TestType c2 = c1;
Console.WriteLine($"C2: {c2}");
TestType c3 = new TestType()
{
    Number = 1,
    Name = "Name"
};

Console.WriteLine($"C3: {c3}");
Console.WriteLine($"c1 == c3 {c1 == c3}");
Console.WriteLine("C1.Equals C3: {0}", c1.Equals(c3));   
Console.WriteLine("C1 != C3: {0}",c1 != c3);
Console.WriteLine("C1 Equals C2 {0}", c1.Equals(c2));
Console.WriteLine("C1 == C2: {0}", c1 == c2);
Console.WriteLine("C2 == C3: {0}",c2 == c3);
Console.WriteLine("C2 Equals C3: {0}", c2.Equals(c3));




public record struct TestType
{
    public int Number { get; set; }
    public string Name { get; set; }
}

