using System;
using System.Collections.Generic;
using System.Text;

namespace assignment9
{
    internal class part1
    {
        /*   Part 01: Theoretical Questions

Q1 - Object Copying*
a) Both variables point to the same object in memory. No new object is created.
b) No. `obj2 = obj1` copies only the reference, not the object.
c) Copying reference = same object, change in one affects the other. Copying object = new independent object.

Q2 - Shallow Copy vs Deep Copy*
a) Shallow Copy: Copies the object, but reference-type members still point to the same objects.
b) Deep Copy:* Copies the object and creates new copies of all reference-type members.
c) They are shared. Changing them in the copy affects the original.
d) They are duplicated. Changing them in the copy does NOT affect the original.
e) When the object has a list / object you will modify independently,
e.g. `Shipment` has `List<Item>` - use Deep Copy so editing items in the copy does not change the original.

Q3 - Static Members

a) Static field:* Shared by all objects, belongs to the class. Instance field: each object has its own copy.
b) Static method:* Belongs to the class, called by `ClassName.Method()`.
        No, it cannot directly access instance members because there is no `this`.
c) Static constructor:* Initializes static members. Executed once, automatically before first use of the class.
d) Static class:* Cannot be instantiated, contains only static members. No, you cannot create an object from it.

Q4 - Extension Methods

a) A method that adds new behavior to an existing type without modifying it.
b) `this` keyword in the first parameter.
c) Inside a static class, as a static method.
d) No. It can only access public members.

Q5 - Partial Classes and Partial Methods

a) One class split across multiple files using `partial`, compiled as one class.
b) To organize large classes, separate auto-generated code from manual code, and allow multiple developers to work on the same class.
c) A method declared in one part without a body, and optionally implemented in another part. 
        It must be inside a `partial` class, return `void`, have no access modifier (implicitly `private`), and end with 
        `;`. Example: `partial void OnNameChanged();`
d) Nothing, no error. The compiler removes the declaration and all calls to it. */
    }
}
