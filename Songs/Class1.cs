using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Songs
{
    internal class Song
    {

        public string name;
        public string singer;
        public string genre;
        public double time;
        public int year;
        public string album;

        public Song(string name, string singer, string genre, double time, int year, string album)
        {
            this.name = name;
            this.singer = singer;
            this.genre = genre;
            this.time = time;
            this.year = year;
            this.album = album;
        }

        public Song(Song t)
        {
            this.name = t.name;
            this.singer = t.singer;
            this.genre = t.genre;
            this.time = t.time;
            this.year = t.year;
            this.album = t.album;
        }


        public override string ToString()
        {
            return $"Name: {this.name} \nSinger: {this.singer}\nGenre: {this.genre} \nTime(sec): {this.time}\nYear: {this.year} \nAlbum: {this.album}\n";
        }


    }
}
