namespace Assignments
{
    /// <summary>
    /// Root class of the application
    /// </summary>
    internal class Program
    {
        public record MusicalNote(string name, double frequency, int duration);

        /// <summary>
        /// Root method of the application
        /// </summary>
        public static void Main()
        {
            List<MusicalNote> musicalNotes = new List<MusicalNote>()
            {
                new MusicalNote("C", 261.63, 200),
                new MusicalNote("C#", 277.18, 300),
                new MusicalNote("D", 293.66, 250),
                new MusicalNote("D#", 311.13, 400),
                new MusicalNote("E", 329.63, 600),
                new MusicalNote("F", 349.23, 300),
                new MusicalNote("F#", 369.99, 400),
                new MusicalNote("G", 392.00, 450),
                new MusicalNote("G#", 415.30, 250),
                new MusicalNote("A", 440.30, 250),
                new MusicalNote("A#", 466.00, 500),
            };
            string userChoice = "N";
            Console.Write("Enter musical notes separate by space : ");
            string userInput = Console.ReadLine().ToUpper();

            string[] userMusicalNotes = userInput.Split(" ");

            do
            {
                Console.Write("\nPlaying Musical Notes : ");
                foreach (string note in userMusicalNotes)
                {
                    if (musicalNotes.Any(i => i.name == note))
                    {
                        MusicalNote currentNoteDetails = musicalNotes.Where(i => i.name == note).First();
                        Console.Beep((int)currentNoteDetails.frequency, currentNoteDetails.duration);
                        Console.Write(currentNoteDetails.name + " ");
                    }
                }

                Console.Write("\nDo you want to replay again[Y/N] : ");
                userChoice = Console.ReadLine();
            }
            while (userChoice.ToUpper() == "Y");
        }
    }
}