using MovieApp.Models;
using System.Collections.Generic;

namespace MovieApp.Helper
{
    public interface ILiveMovieDataProvider
    {
        List<LiveMovieModel> ProvideInfor();
    }

    public interface ILastMovieDataProvider
    {
        List<LastMovieModel> ProvideInfor();
    }

    public interface ITopRatedDataProvider
    {
        List<TopRatedModel> ProvideInfor();
    }

    public interface ICastDataProvider
    {
        List<CastModel> ProvideInfor();
    }

    public interface IDirectorDataProvider
    {
        List<DirectorModel> ProvideInfor();
    }
}
