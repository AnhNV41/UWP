using MovieApp.Helper;
using MovieApp.Models;
using System.Collections.Generic;

namespace MovieApp.DataProvider
{
    public class LiveMovieDataProviderInitialize : ILiveMovieDataProvider
    {
        public List<LiveMovieModel> tempLiveMovie;

        public List<LiveMovieModel> ProvideInfor()
        {
            return tempLiveMovie;
        }

        public LiveMovieDataProviderInitialize()
        {
            tempLiveMovie = new List<LiveMovieModel>
            {
                new LiveMovieModel()
                {
                    ImagePath="MovieApp.Resources.shiapman.jpg",
                    Title="Ashiap Man 2022",
                    Color="#7D4814"
                },
                 new LiveMovieModel()
                {
                    ImagePath="MovieApp.Resources.avatartrailer.jpg",
                    Title="Avatar 2022",
                    Color="#47B0C1"
                },
                  new LiveMovieModel()
                {
                    ImagePath="MovieApp.Resources.glassonion.jpg",
                    Title="Glass Onion 2022",
                    Color="#1A5EA5"
                },
                   new LiveMovieModel()
                {
                    ImagePath="MovieApp.Resources.schoolforgoodandevil.jpeg",
                    Title="The School...",
                    Color="#A37084"
                },
                    new LiveMovieModel()
                {
                   ImagePath="MovieApp.Resources.salt.jpg",
                   Title="Salt 2022",
                   Color="#FFFFFF"
                },
            };
        }
    }

    public class LastMovieDataProviderInitialize : ILastMovieDataProvider
    {
        public List<LastMovieModel> tempLastMovie;

        public List<LastMovieModel> ProvideInfor()
        {
            return tempLastMovie;
        }
        public LastMovieDataProviderInitialize()
        {
            tempLastMovie = new List<LastMovieModel>
            {
                new LastMovieModel()
                {
                    ImagePath="MovieApp.Resources.avatartrailer.jpg",
                    TrailerImagePath="MovieApp.Resources.avatartrailer.jpg",
                    TrailerMediaSource="http://commondatastorage.googleapis.com/gtv-videos-bucket/sample/TearsOfSteel.mp4",
                    Title="Avatar: The Way Of Water",
                    Content="Jake Sully and Ney'tiri have formed a family and are doing everything to stay together. However, they must leave their home and explore the regions of Pandora",
                    Code=0
                },
                new LastMovieModel()
                {
                    ImagePath="MovieApp.Resources.glassonion.jpg",
                    TrailerImagePath="MovieApp.Resources.glassoniontrailer.jpg",
                    TrailerMediaSource="http://commondatastorage.googleapis.com/gtv-videos-bucket/sample/ElephantsDream.mp4",
                    Title="Glass Onion: A knives Onion",
                    Content="Jake Sully and Ney'tiri have formed a family and are doing everything to stay together. However, they must leave their home and explore the regions of Pandora",
                    Code=1
                },
                new LastMovieModel()
                {
                    ImagePath="MovieApp.Resources.schoolforgoodandevil.jpeg",
                    TrailerImagePath="MovieApp.Resources.schoolforgoodandeviltrailer.jpeg",
                    TrailerMediaSource="https://file-examples.com/storage/fec6ed21bf63d96b49d1196/2017/04/file_example_MP4_480_1_5MG.mp4",
                    Title="The School for Good and Evil",
                    Content="Jake Sully and Ney'tiri have formed a family and are doing everything to stay together. However, they must leave their home and explore the regions of Pandora",
                    Code = 2
                },
                new LastMovieModel()
                {
                    ImagePath="MovieApp.Resources.shiapman.jpg",
                    TrailerImagePath="MovieApp.Resources.shiapmantrailer.jpg",
                    TrailerMediaSource="http://commondatastorage.googleapis.com/gtv-videos-bucket/sample/ForBiggerEscapes.mp4",
                    Title="Ashiap Man 2022",
                    Content="Jake Sully and Ney'tiri have formed a family and are doing everything to stay together. However, they must leave their home and explore the regions of Pandora",
                    Code=3

                },
                new LastMovieModel()
                {
                   ImagePath="MovieApp.Resources.salt.jpg",
                   TrailerImagePath="MovieApp.Resources.salttrailer.jpg",
                   TrailerMediaSource="http://commondatastorage.googleapis.com/gtv-videos-bucket/sample/ForBiggerFun.mp4",
                   Title="Salt 2022",
                   Content="Jake Sully and Ney'tiri have formed a family and are doing everything to stay together. However, they must leave their home and explore the regions of Pandora",
                   Code=4
                },

            };
        }
    }

    public class TopRatedDataProviderInitialize : ITopRatedDataProvider
    {
        public List<TopRatedModel> tempTopRated;
        public List<TopRatedModel> ProvideInfor()
        {
            return tempTopRated;
        }
        public TopRatedDataProviderInitialize()
        {
            tempTopRated = new List<TopRatedModel>
            {
                new TopRatedModel()
                {
                    ImagePath="MovieApp.Resources.thewitcher.jpg",
                    Title="The Witcher:Blood Origin",
                    Time="On Going",
                    Category="Thriller"
                },
                 new TopRatedModel()
                {
                    ImagePath="MovieApp.Resources.shiapmantrailer.jpg",
                    Title="Shiapman:Blood Origin",
                    Time="3h 12m",
                    Category="Thriller"
                },
                  new TopRatedModel()
                {
                    ImagePath="MovieApp.Resources.salttrailer.jpg",
                    Title="Salt:Blood Origin",
                    Time="3h 12m",
                    Category="Thriller"
                },
                   new TopRatedModel()
                {
                    ImagePath="MovieApp.Resources.glassoniontrailer.jpg",
                    Title="Glass Onion:Blood Origin",
                    Time="3h 12m",
                    Category="Thriller"
                },
                    new TopRatedModel()
                {
                   ImagePath="MovieApp.Resources.avatartrailer.jpg",
                   Title="Avatar:The Way Of Water",
                   Time="3h 12m",
                   Category="Sci-Fi"
                },
            };

        }
    }

    public class CastDataProviderInitialize : ICastDataProvider
    {
        public List<CastModel> tempCast;
        public List<CastModel> ProvideInfor()
        {
            return tempCast;
        }
        public CastDataProviderInitialize()
        {
            tempCast = new List<CastModel>
            {
                new CastModel()
                {
                    ImagePath="MovieApp.Resources.katewinslet.jpg",
                    Title="Kate Winslet",
                    LatestMovieCode=0

                },
                new CastModel()
                {
                    ImagePath="MovieApp.Resources.zoesaldana.jpg",
                    Title="Zoe Saldana",
                    LatestMovieCode=0


                },
                new CastModel()
                {
                    ImagePath="MovieApp.Resources.samworthington.jpg",
                    Title="Sam Worthington",
                    LatestMovieCode=0
                },
                new CastModel()
                {
                    ImagePath="MovieApp.Resources.davebautista.jpg",
                    Title="Dave Bautista",
                    LatestMovieCode=0
                },
                new CastModel()
                {
                    ImagePath="MovieApp.Resources.edwartnorton.jpg",
                    Title="Edwart Notorn",
                    LatestMovieCode=0
                },
                new CastModel()
                {
                    ImagePath="MovieApp.Resources.ethanhawke.jpg",
                    Title="Ethan Hawke",
                    LatestMovieCode=1

                },
                new CastModel()
                {
                    ImagePath="MovieApp.Resources.ferryirawan.jpg",
                    Title="Ferry Irawan",
                    LatestMovieCode=1


                },
                new CastModel()
                {
                    ImagePath="MovieApp.Resources.frazerharrison.jpg",
                    Title="Frazer Harrison",
                    LatestMovieCode=1
                },
                new CastModel()
                {
                    ImagePath="MovieApp.Resources.gagal.jpg",
                    Title="Gagal",
                    LatestMovieCode=1
                },
                new CastModel()
                {
                    ImagePath="MovieApp.Resources.gayarambut.jpg",
                    Title="Gaya Rambut",
                    LatestMovieCode=1
                },
                 new CastModel()
                {
                    ImagePath="MovieApp.Resources.jamescameron.jpg",
                    Title="James Cameron",
                    LatestMovieCode=2

                },
                new CastModel()
                {
                    ImagePath="MovieApp.Resources.janellemonae.jpg",
                    Title="Janel Lemonae",
                    LatestMovieCode=2


                },
                new CastModel()
                {
                    ImagePath="MovieApp.Resources.kerrywashington.jpg",
                    Title="Kerry Washington",
                    LatestMovieCode=2
                },
                new CastModel()
                {
                    ImagePath="MovieApp.Resources.kityoung.jpg",
                    Title="Kit Young",
                    LatestMovieCode=2
                },
                new CastModel()
                {
                    ImagePath="MovieApp.Resources.kompas.jpg",
                    Title="Kompas",
                    LatestMovieCode=2
                },
                 new CastModel()
                {
                    ImagePath="MovieApp.Resources.michelleeyon.jpg",
                    Title="Michelle Eyon",
                    LatestMovieCode=3

                },
                new CastModel()
                {
                    ImagePath="MovieApp.Resources.zoesaldana.jpg",
                    Title="Zoe Saldana",
                    LatestMovieCode=3
                },
                new CastModel()
                {
                    ImagePath="MovieApp.Resources.rachelbloom.jpg",
                    Title="Rachel Bloom",
                    LatestMovieCode=3
                },
                new CastModel()
                {
                    ImagePath="MovieApp.Resources.reza.jpeg",
                    Title="Dave Bautista",
                    LatestMovieCode=3
                },
                new CastModel()
                {
                    ImagePath="MovieApp.Resources.edwartnorton.jpg",
                    Title="Edwart Notorn",
                    LatestMovieCode=3
                },
                 new CastModel()
                {
                    ImagePath="MovieApp.Resources.katewinslet.jpg",
                    Title="Kate Winslet",
                    LatestMovieCode=4

                },
                new CastModel()
                {
                    ImagePath="MovieApp.Resources.paulfeig.jpg",
                    Title="Zoe Saldana",
                    LatestMovieCode=4


                },
                new CastModel()
                {
                    ImagePath="MovieApp.Resources.samworthington.jpg",
                    Title="Sam Worthington",
                    LatestMovieCode=4
                },
                new CastModel()
                {
                    ImagePath="MovieApp.Resources.natashaniole.jpg",
                    Title="Dave Bautista",
                    LatestMovieCode=4
                },
                new CastModel()
                {
                    ImagePath="MovieApp.Resources.edwartnorton.jpg",
                    Title="Edwart Notorn",
                    LatestMovieCode=4
                },
            };
        }
    }

    public class DirectorDataProviderInitialize : IDirectorDataProvider
    {
        public List<DirectorModel> tempDirector;
        public List<DirectorModel> ProvideInfor()
        {
            return tempDirector;
        }
        public DirectorDataProviderInitialize()
        {
            tempDirector = new List<DirectorModel>
            {
                new DirectorModel()
                {
                    ImagePath="MovieApp.Resources.katewinslet.jpg",
                    Title="Kate Winslet",
                    LatestMovieCode=0
                },
                new DirectorModel()
                {
                    ImagePath="MovieApp.Resources.zoesaldana.jpg",
                    Title="Zoe Saldana",
                    LatestMovieCode=0


                },
                new DirectorModel()
                {
                    ImagePath="MovieApp.Resources.samworthington.jpg",
                    Title="Sam Worthington",
                    LatestMovieCode=0
                },
                new DirectorModel()
                {
                    ImagePath="MovieApp.Resources.ethanhawke.jpg",
                    Title="Ethan Hawke",
                    LatestMovieCode=1

                },
                new DirectorModel()
                {
                    ImagePath="MovieApp.Resources.ferryirawan.jpg",
                    Title="Ferry Irawan",
                    LatestMovieCode=1


                },
                new DirectorModel()
                {
                    ImagePath="MovieApp.Resources.frazerharrison.jpg",
                    Title="Frazer Harrison",
                    LatestMovieCode=1
                },
                new DirectorModel()
                {
                    ImagePath="MovieApp.Resources.jamescameron.jpg",
                    Title="James Cameron",
                    LatestMovieCode=2

                },
                new DirectorModel()
                {
                    ImagePath="MovieApp.Resources.janellemonae.jpg",
                    Title="Janel Lemonae",
                    LatestMovieCode=2


                },
                new DirectorModel()
                {
                    ImagePath="MovieApp.Resources.kerrywashington.jpg",
                    Title="Kerry Washington",
                    LatestMovieCode=2
                },
                new DirectorModel()
                {
                    ImagePath="MovieApp.Resources.michelleeyon.jpg",
                    Title="Michelle Eyon",
                    LatestMovieCode=3

                },
                new DirectorModel()
                {
                    ImagePath="MovieApp.Resources.zoesaldana.jpg",
                    Title="Zoe Saldana",
                    LatestMovieCode=3


                },
                new DirectorModel()
                {
                    ImagePath="MovieApp.Resources.rachelbloom.jpg",
                    Title="Rachel Bloom",
                    LatestMovieCode=3
                },
                new DirectorModel()
                {
                    ImagePath="MovieApp.Resources.katewinslet.jpg",
                    Title="Kate Winslet",
                    LatestMovieCode=4

                },
                new DirectorModel()
                {
                    ImagePath="MovieApp.Resources.paulfeig.jpg",
                    Title="Zoe Saldana",
                    LatestMovieCode=4


                },
                new DirectorModel()
                {
                    ImagePath="MovieApp.Resources.samworthington.jpg",
                    Title="Sam Worthington",
                    LatestMovieCode=4
                },
            };
        }
    }
}
