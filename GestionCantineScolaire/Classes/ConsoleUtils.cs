using ObjectDumper;

namespace GestionCantineScolaire.Utilities;

class ConsoleUtils
{
    public static void Dump(object ValueToShow, string name)
    {
        using (TextWriter writer = Console.Out)
        {
            Dumper.Dump(ValueToShow, name, writer);
        }
    } 
}