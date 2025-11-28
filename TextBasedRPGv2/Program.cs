// See https://aka.ms/new-console-template for more information
// See https://aka.ms/new-console-template for more information

// TRACK SCENE + RESOURCES
Scene currentScene = Scene.WakingUp;
Dictionary<string, int> resources = new Dictionary<string, int>(); // empty resource dictionary

Console.WriteLine("You're forced awake by a sharp pain in the back of your head. You can't seem to remember much of anything.");
Console.WriteLine("You look around. You're in a clearing in a forest. You hear some birds chirping but nothing else.");
Console.WriteLine("You're wearing rags and don't have anything with you. You sit up.");

var isPlaying = true;

while (isPlaying)
{
    Console.WriteLine();

    // SCENE SELECTION
    switch (currentScene)
    {
        case Scene.WakingUp:
            Console.WriteLine("What do you do?");
            Console.WriteLine("1) Look around.");
            Console.WriteLine("2) Lay back down and sleep.");
            Console.WriteLine("3) Pray.");
            Console.WriteLine("4) Quit.");
            Console.Write("> ");

            var input = Console.ReadLine()?.Trim().ToLowerInvariant();

            switch (input)
            {
                case "1":
                case "look":
                    Console.WriteLine("You scan the tree line. You see a mountain to your right and a trail through the trees in that direction.");
                    currentScene = Scene.ClearingAfterLooking;   // <--- scene changes here
                    break;

                case "2":
                case "sleep":
                    Console.WriteLine("You lay down and sleep for a while, exhausted. You wake up feeling well rested though still a bit groggy hours later. By now it is night. You can see nothing, and you feel fear in your heart.");
                    currentScene = Scene.ClearingAfterSleeping; // <--- alternate scene
                    break;

                case "3":
                case "pray":
                    Console.WriteLine("You pray to whatever you believe in. You feel slightly reassured that things will be okay.");
                    break;

                case "4":
                case "quit":
                    Console.WriteLine("Goodbye!");
                    isPlaying = false;
                    break;
                    
                default:
                    Console.WriteLine("You hesitate, unsure. Try typing 1, 2, 3, or 4 (or words like look/pray).");
                    break;
            }
            break;


        case Scene.ClearingAfterLooking:
            Console.WriteLine("The forest seems less threatening now that you've gathered yourself. The trail ahead leads into thicker woods.");
            Console.WriteLine("Where now?");
            Console.WriteLine("1) Follow the trail.");
            Console.WriteLine("2) Stay and search the clearing.");
            Console.WriteLine("3) Pray.");
            Console.WriteLine("4) Quit.");
            Console.Write("> ");

            var input2 = Console.ReadLine()?.Trim().ToLowerInvariant();

            switch(input2)
            {
                case "1": currentScene = Scene.TrailAfterClearing; break;
                case "2": Console.WriteLine("You search the area, but find nothing." ); break;
                case "3": Console.WriteLine("You pray again, quietly."); break;
                case "4": Console.WriteLine("Goodbye!"); isPlaying = false; break;
                default: Console.WriteLine("Unknown choice."); break;
            }
            break;


        case Scene.ClearingAfterSleeping:
            Console.WriteLine("Night surrounds you. The forest feels alive and predatory. You regret sleeping.");
            Console.WriteLine("What now?");
            Console.WriteLine("1) Feel your way to the trail blindly.");
            Console.WriteLine("2) Pray harder.");
            Console.WriteLine("3) Quit.");
            Console.Write("> ");

            var input3 = Console.ReadLine()?.Trim().ToLowerInvariant();

            switch(input3) 
            {
                case "1": currentScene = Scene.TrailAfterClearing; break;
                case "2": Console.WriteLine("You beg for help. The forest does not answer."); break;
                case "3": Console.WriteLine("Goodbye!"); isPlaying = false; break;
                default: Console.WriteLine("Unknown choice."); break;
            }
            break;


        case Scene.TrailAfterClearing:
            Console.WriteLine("The trees close around you. A path winds deeper toward the mountain. Something stirs in the dark.");
            Console.WriteLine("Continue? (y/n)");
            Console.Write("> ");

            var input4 = Console.ReadLine()?.Trim().ToLowerInvariant();
            if(input4 == "y") 
            {
                Console.WriteLine("You walk onward into uncertainty..."); currentScene = Scene.TrailContinued;
            }
            else if(input4 == "n") currentScene = Scene.WakingUp;
            break;
        case Scene.TrailContinued:
            Console.WriteLine("You continue down the trail. You see smoke rising in the distance. To your right, you see a river.");
            Console.WriteLine("What do you do?");
            Console.WriteLine("1) Continue onwards.");
            Console.WriteLine("2) Go to the river.");
            Console.WriteLine("3) Pray.");
            Console.WriteLine("4) Cut through the forest and investigate the smoke.");
            Console.WriteLine("5) Quit.");
            Console.Write("> ");

            input2 = Console.ReadLine()?.Trim().ToLowerInvariant();

            switch(input2)
            {
                case "1": currentScene = Scene.TrailContinued2; break;
                case "2": currentScene = Scene.River; break;
                case "3": Console.WriteLine("You pray to whatever you believe in. You feel slightly reassured that things will be okay."); break;
                case "5": Console.WriteLine("Goodbye!"); isPlaying = false; break;
                default: Console.WriteLine("Unknown choice."); break;
            }
            break;
        case Scene.River:
            Console.WriteLine("You move through the trees and bushes to get to the river. It's a beautiful day out. Fish are swimming in the river. You hear a few birds chirping again.");
            Console.WriteLine("What do you do?");
            Console.WriteLine("1) Drink from the river.");
            Console.WriteLine("2) Sit down and rest.");
            Console.WriteLine("3) Go back.");
            Console.WriteLine("4) Take a nap.");
            Console.WriteLine("5) Quit.");
            Console.Write("> ");

            input2 = Console.ReadLine()?.Trim().ToLowerInvariant();

            switch(input2)
            {
                case "1": Console.WriteLine("You cup your hands and drink the cold water. It's refreshing."); break;
                case "2": Console.WriteLine("You sit down and rest, listening to the river flow by."); break;
                case "3": currentScene = Scene.TrailContinued; break;
                case "4": Console.WriteLine("You lie back and take a brief nap by the river."); break;
                case "5": Console.WriteLine("Goodbye!"); isPlaying = false; break;
                default: Console.WriteLine("Unknown choice."); break;
            }
            break;
    }
}

enum Scene
{
    WakingUp,
    ClearingAfterLooking,
    ClearingAfterSleeping,
    TrailAfterClearing,
    TrailContinued,
    River,
    TrailContinued2,
    
}
