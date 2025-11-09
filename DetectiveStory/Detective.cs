using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DetectiveStory
{
    internal class Detective
    {
        public string Name { get; private set; }
        public string Gender { get; private set; }

        public Detective(string name, string gender)
        {
            Name = name;
            Gender = gender;
        }
        public string GetGreeting()
        {
            if (Gender == "Male")
                return $"Hello Detective Mr. {Name}";
            else if (Gender == "Female")
                return $"Hello Detective Ms. {Name}";
            else
                return $"Hello Detective {Name}";
        }
    }
    internal class GameManager
    {
        public Detective CurrentDetective { get; private set; }

        public bool CreateDetective(string name, string gender)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                return false;
            }

            CurrentDetective = new Detective(name, gender);
            return true;
        }

        public string GetGreeting()
        {
            return CurrentDetective?.GetGreeting();
        }
    }


    public class Evidence
    {
        public string Name { get; set; }
        public PictureBox RoomPic { get; set; }
        public PictureBox InventoryPic { get; set; }
        public string Room { get; }
        public bool IsCollected { get; private set; } = false;

        public Evidence(string name, PictureBox roomPic, PictureBox inventoryPic, string room)
        {
            Name = name;
            RoomPic = roomPic;
            InventoryPic = inventoryPic;

            RoomPic.Visible = true;
            InventoryPic.Visible = false;

            RoomPic.Click += (s, e) => CollectEvidence();
            Room = room;
        }

        public void CollectEvidence()
        {
            RoomPic.Visible = false;
            InventoryPic.Visible = true;
            IsCollected = true; // <- reliably tracks collection
        }
    }
    public abstract class Puzzle
    {
        protected Dictionary<string, string> riddles = new Dictionary<string, string>();
        private string currentRiddle;
        private string currentAnswer;
        public int AttemptsLeft { get; private set; } = 3;
        private int currentRiddleIndex;
        public bool IsSolved { get; private set; } = false;


        public string GetRandomRiddle()
        {
            var rand = new Random();
            int index = rand.Next(riddles.Count);
            var pair = riddles.ElementAt(index);
            currentRiddle = pair.Key;
            currentAnswer = pair.Value;
            AttemptsLeft = 3;
            return currentRiddle;
        }

        public bool CheckAnswer(string answer)
        {
            AttemptsLeft--;
            return string.Equals(currentAnswer, answer, StringComparison.OrdinalIgnoreCase);
        }

        public bool HasAttemptsLeft()
        {
            return AttemptsLeft > 0;
        }
    }

    public class Bedroom : Puzzle
    {
        public Bedroom()
        {
            riddles.Add("Spot the odd one Mirror, Hair Brush, Wrench, Cloths, Pillow", "Wrench");
            riddles.Add("Match the color of common bedroom items. Pillow(White), Bedsheet(Blue), Lamp(yellow)", "White Blue Yellow");
            riddles.Add("What has legs but doesn’t walk?", "Bed");
            riddles.Add("You use me to rest but I am not alive.", "Pillow");
            riddles.Add("What room do ghosts avoid?", "Living Room");
        }
    }

    public class Kitchen : Puzzle
    {
        public Kitchen()
        {
            riddles.Add("What has a handle but never opens?", "Mug");
            riddles.Add("You use me to eat soup, but I’m not a fork.", "Spoon");
            riddles.Add("what comes next: knife, spoon, fork, ??", "Plate");
            riddles.Add("I’m full of holes but still hold water.", "Sponge");
            riddles.Add("I get sharper the more you use me. What am I?", "Knife");
        }
    }

    public class Library : Puzzle
    {
        public Library()
        {
            riddles.Add("Seven books are labeled with the letters O, B, S, R, V, E, and E. Player must rearrange them to form a meaningful word.", "Observe");
            riddles.Add("I can take you places without moving.", "Book");
            riddles.Add("I stay locked up until you read me. Then I’m free as can be. What am I", "Diary");
            riddles.Add("What building has the most stories?", "Library");
            riddles.Add("You can read me but I’m not alive.", "Book");
        }
    }

    public class Garden : Puzzle
    {
        public Garden()
        {
            riddles.Add("I’m green and grow but I’m not jealous.", "Grass");
            riddles.Add("I rise in the morning and sleep at night. What am I?", "Sun");
            riddles.Add("I’m tall and have leaves but not a book.", "Tree");
            riddles.Add("I’m planted in soil and bloom. What am I?", "Flower");
            riddles.Add("I buzz and help flowers grow. What am I?", "Bee");
        }
    }



}
