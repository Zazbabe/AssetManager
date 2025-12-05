/*
 I'm gonna make a C# program that manages assets in the company
Computers: Laptps, Stationary
Phones
* I need attributes like: Purchase Date, End Of Life-Date, Model, Price
* I need to be able to add new assets via console input and print them out
* I store the assets in a list
 */

//this lets me use the class Asset to store my assets in the list where each value is an object of the class Asset
using AssetManager;
using static System.Net.Mime.MediaTypeNames;

Console.WriteLine("Välkommen till Produkthanteraren!");
Console.WriteLine();

//this is the bool for the loop
bool Looping = true;

//this is the exitword to exit the program
string ExitWord = "Q";
string ExitWord1 = "q";

//this list will hold all assets and each asset will be stored with all of its values in one container just as a cell in Excel where each cell holds an Asset
List<Asset> ListOfAssets = new List<Asset>();

//while loop to add products
//Runs as long as the condition is TRUE
while (Looping)
{
    //This instruction needs to be IN the loop as the user needs the instructions every time to add a new product
    Console.WriteLine("Skriv in produkter. Avsluta genom att skriva 'Q'.");

    //asks for the asset type
    Console.WriteLine("Ange vilken sorts produkt du vill registrera:  (Dator, telefon tex)");
    string type = Console.ReadLine();
    if (type == ExitWord || type == ExitWord1) break;

    Console.WriteLine("Ange märket: (ex Samsung, iPhone)");
    string brand = Console.ReadLine();
    if (brand == ExitWord || brand == ExitWord1) break;

    Console.WriteLine("Ange modellen: (ex 16, SE, A56) ");
    string model = Console.ReadLine();
    if (model == ExitWord || model == ExitWord1) break;

    //todo later - place an try-catch here if its the wrong format - every DateTime needs this
    //Since all input data is a string I need to parse it to the correct datatype
    Console.WriteLine("Vilket datum köptes produkten in? (Använd datumformatet ÅÅÅÅ-MM-DD)");
    DateTime purchaseDate = DateTime.Parse(Console.ReadLine());
    if (purchaseDate.ToString() == ExitWord || purchaseDate.ToString() == ExitWord1) break;

    //parse here as well, just different datatypes
    Console.WriteLine("Ange pris vid inköpsdatum: ");
    decimal price = decimal.Parse(Console.ReadLine());
    if (price.ToString() == ExitWord || price.ToString() == ExitWord1) break;

    //Creates an real asset from the class Asset and takes the input and assign to the correkt variable. 
    Asset AssetBox = new Asset(
            type,
            brand,
            model,
            purchaseDate,
            price
        );
        /* the code above could also have been:
         AssetBox.Model = model;                   // Set Model
         AssetBox.PurchaseDate = purchaseDate;      // Set PurchaseDate
         AssetBox.Price = price;               // Set Price
         But the code that I chose is more readable and shorter
        It looks like a JSON, but its NOT. It's called Object Initializing */

        //Adds the value of the Input in AssetBox to the list ListOfAssets by the function Add
        ListOfAssets.Add(AssetBox);

        Console.WriteLine("Produkten är tillagd!");
        Console.WriteLine();
    
}

//makes some space in the console before printing out the list
Console.WriteLine();
Console.WriteLine();
Console.WriteLine();

//write out the headlines in the console
Console.WriteLine("TYPE      BRAND      MODEL       PURCHASEDATE    EXPIRATIONDATE");
Console.WriteLine("---------------------------------------------------------------");

//loops over the objects in the list and write out them all, in one line with each value, formatted with monospace 
foreach (Asset Item in ListOfAssets)
    {
        Console.WriteLine($"{Item.Type,-9} {Item.Brand,-10} {Item.Model,-9} {Item.PurchaseDate.ToString("yyyy-MM-dd"),12} {Item.EndOfLifeDate.ToString("yyyy-MM-dd"),15}");
    }
