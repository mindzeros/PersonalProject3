namespace Server
{
    internal class Program
    {
        static void Main(string[] args)
        {
            GameServer gameServer = new GameServer();

            gameServer.Init();
            gameServer.Start();

            while (!Console.KeyAvailable)
            {
                gameServer.Update();
                Thread.Sleep(15);
            }

            gameServer.Stop();
        }
    }
}