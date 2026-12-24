using HttpTest;

var test = new Test(new HttpClient());

await test.TestGetAsync();

Console.WriteLine("Hello, World!");
