#!/usr/bin/env dotnet

using System.Runtime.CompilerServices;

int i = 23;
object boxed = i;

int unboxed = (int)boxed;

Console.WriteLine(unboxed);
Console.WriteLine(i);
Console.WriteLine(boxed);

// long wrong = (long)boxed;

Console.WriteLine(sizeof(int));

print(23);
int b;
print(b);

void print(int value)
{
    Console.WriteLine(value);
}