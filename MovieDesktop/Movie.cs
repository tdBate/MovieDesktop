using System;
using System.Collections.Generic;
using System.Text;

namespace MovieDesktop
{
    internal class Movie
    {
        private int id;
        private string title;
        private string genre;
        private int year;
        private double rating;

        public Movie(int id, string title, string genre, int year, double rating)
        {
            this.id = id;
            this.title = title;
            this.genre = genre;
            this.year = year;
            this.rating = rating;
        }

        public int Id { get => id; }
        public string Title { get => title; }
        public string Genre { get => genre; }
        public int Year { get => year; }
        public double Rating { get => rating; }
    }
}
