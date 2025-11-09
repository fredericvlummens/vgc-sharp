

using Domain;

Member c = new(1, "Theben Tervile", "Corneel");
Member m = new(2, "De Groef", "Machteld");
Member f = new(3, "Vlummens", "Frédéric");

IList<Member> members = [ c, m, f ];

Console.WriteLine(members.Count);