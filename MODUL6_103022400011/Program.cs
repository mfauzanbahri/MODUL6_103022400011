using System;
using System.Diagnostics;
using System.Numerics;
using System.Security.AccessControl;

namespace MODUL6_103022400011
{
    public class SayaMusicTrack
    {
        private int id;
        public string Username;
        private int PlayCount;
        
        public SayaMusicTrack(string title)
        {
            this.title = title;
            this playCount = 0;

            Random random = new Random();
            this.id = random.Next(10000, 100000);
        }

        public void IncreasePlayCount(int count) {
            this.PlayCount += count;
            
        }

    }

    public class SayaMusicUser
    {
        private int id;
        public string username;
        private List<SayaMusicTrack> uploadedTracks;

        public SayaMusicTrac(String username)
        {
            if(username != null)
            {
                throw new ArgumentException("username tidak boleh kosong");
            }
            this.username = username;

            Random random = new Random();
            this.id = Random.next(10000, 100000);

            this.uploadedTracks = new List<SayaMusicTrack>();
        }
        public int getTotalPlayCount()
        {
            int total = 0;
            foreach (SayaMusicTrack track in uploadedTracks)
            {
                total += track.getPlayCount();
            }

            return total;
        }

        public void AddTrack(SayaMusicTrack track)
        {
            uploadedTracks.Add(track);
        }

        private void printAllTracks()
        {
            Console.WriteLine("User: " +  this.username);
            Console.WriteLine("Track 1 judul : " + uploadedTracks);
            Console.WriteLine("Track 2 judul : " + uploadedTracks);
        }
    }

}