
        //Q1
/*
int pages=464;
if (pages > 300)
{
    system.Console.WriteLine("Long Book");
}
else
{
    system.Console.WriteLine("Short Book");
}
*/

       //Q2
 /*
int pages=464;
bool isAvaliable=true;
if (pages>300 && isAvaliable)
{
    system.Console.WriteLine("You can borrow this book");
}
else
{
     system.Console.WriteLine("You can not borrow this book");
}
*/

        //Q3
/*
String title = "Refactoring";
switch(title)
{
    case"Clean Code":
    system.Console.WriteLine("Great choice!");
    break;
    case"Refactoring":
    system.Console.WriteLine("Nicepick!");
    break;
    default:
    system.Console.WriteLine("Never heard of it");
    break;
}
*/

       //Q4
/*
int pages=464;
string sizeLable;
 sizeLable = pages>300? "Long Book" : "Short Book";
 System.Console.WriteLine(sizeLable);
*/

       //Q5
/*
string[]books= {"Clean Code","The Pragmatic Programmer","Refactoring"};
for(int i=0;i<books.Length;i++)
{
    System.Console.WriteLine(i+1+"."+books[i]);
}
*/

       //Q6
/*
string[]books= {"Clean Code","The Pragmatic Programmer","Refactoring"};
int j=0;
while(j<books.Length)
{
    System.Console.WriteLine(books[j]);
    j++;
}
*/

      //Q7
/*
string[]books= {"Clean Code","The Pragmatic Programmer","Refactoring"};
int y=0;
do
{
    System.Console.WriteLine(books[y]);
    y++;
}
    while(y<books.Length);
*/

     //Q8
/*
string[]books= {"Clean Code","The Pragmatic Programmer","Refactoring"};
foreach(string book in books)
{
    System.Console.WriteLine(book);
}
*/

     //Q9
/*
string[]books= {"Clean Code","The Pragmatic Programmer","Refactoring"};
foreach(string book in books)
{
    System.Console.WriteLine(book);
    if (book=="Refactoring")
    {
        break;
    }
}
*/

     //Q10
/*
string[]books= {"Clean Code","The Pragmatic Programmer","Refactoring"};
foreach(string book in books)
{
    if (book=="The Pragmatic Programmer")
    {
        continue;
    } 
       System.Console.WriteLine(book);
}
*/

       //Q11
       /*
string[]books= {"Clean Code","The Pragmatic Programmer","Refactoring"};
PrintFirstBook();
void    PrintFirstBook()
{
    if(books.Length==0)
    {
        return;
    }
    System.Console.WriteLine(books[0]);
}
*/

