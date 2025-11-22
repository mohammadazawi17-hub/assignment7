using Assignment_7;
User person = new PersonUser()
{
    Name = "Mohammed",
    PhoneNumber = "1234567890",
    Email = "email@example.com",
    BirthDate = new DateTime(2001,11,15),
    Status = Status.Single
};
User company = new CompanyUser()
{
    Name = "test",
    PhoneNumber = "1234567890",
    Email = "companyemail@example.com",
    UnifiedNumber = "1234567890",
    ExpirDate = new DateTime(2027, 1, 1)


};

List<Permission> permissions = new List<Permission>()
{
    new Permission()
    {
        Name = "first permission"
    },
    new Permission()
    {
        Name = "second permission"
    },
    new Permission()
    {
        Name = "third permission"
    }

};

Permission permission = new Permission()
{
    Name = "fourth permission"
};

Console.WriteLine(person.ShowInfo());
Console.WriteLine(company.ShowInfo());

person.AddPermission(permissions);
company.AddPermission(permission);

foreach (var item in person.Search("ir",null))
{
    Console.WriteLine($"{item.Id} | {item.Name} | {item.IsHold}");
}


/*foreach (var item in company.Search(null, false))
{
    Console.WriteLine($"{item.Id} | {item.Name} | {item.IsHold}");
}*/
Console.WriteLine("----------------------");
person.HoldPermission(1000);
person.HoldPermission(1001);

foreach (var item in person.Search(null, true))
{
    Console.WriteLine($"{item.Id} | {item.Name} | {item.IsHold}");
}

person.RemovePermission(1000);
