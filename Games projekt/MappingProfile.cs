using AutoMapper;
using Entitis.DTo.Games;
using Entitis.DTo.Players;
using Entitis.DTo.PostMan_Game;
using Entitis.DTo.Users;
using Entitis.Entitis;


namespace Games_projekt
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<User, UserLoginDTo>().ReverseMap();
            CreateMap<User, PostUserPackageTogtherDTO>().ReverseMap();

            CreateMap<UserPackage, PostUserPackageDTo>().ReverseMap();
            CreateMap<PostUserPackageTogtherDTO, PostUserPackageDTo>().ReverseMap();
            CreateMap<GetGameHierarchy, GetGameAccessDTO>().ReverseMap();
            CreateMap<AccessibleGameDto, GetGameHierarchy>().ReverseMap();

            CreateMap<PostPlaySessionsDTO, PlaySession>()
           .ForMember(dest => dest.StartTime,
              opt => opt.MapFrom(src =>
             string.IsNullOrEmpty(src.StartTime)
                 ? default
                 : TimeOnly.ParseExact(src.StartTime, "HH:mm:ss")))
         .ForMember(dest => dest.EndTime,
         opt => opt.MapFrom(src =>
             string.IsNullOrEmpty(src.EndTime)
                 ? default
                 : TimeOnly.ParseExact(src.EndTime, "HH:mm:ss")))
         .ForMember(dest => dest.Duration,
         opt => opt.MapFrom(src =>
             string.IsNullOrEmpty(src.Duration)
                 ? default
                 : TimeOnly.ParseExact(src.Duration, "HH:mm:ss")));

            CreateMap<PlaySession, GetPlaySessionDTO>()
      .ForMember(dest => dest.PlayerName, opt => opt.MapFrom(src => src.Player.PlayerName))
      .ForMember(dest => dest.Duration, opt => opt.MapFrom(src => src.Duration.ToString()))
      .ForMember(dest => dest.StartTime, opt => opt.MapFrom(src => src.StartTime.ToString()))
      .ForMember(dest => dest.EndTime, opt => opt.MapFrom(src => src.EndTime.ToString()))
      .ForMember(dest => dest.CurrentGameName, opt => opt.Ignore()) 
      .ForMember(dest => dest.RootGameName, opt => opt.Ignore());

            CreateMap<Player, PostMainPlayerDTo>()
                .ForMember(dest => dest.StartTime,
                    opt => opt.MapFrom(src => src.StartTime.HasValue
                        ? src.StartTime.Value.ToString("HH:mm")
                        : null))
                .ForMember(dest => dest.EndTime,
                    opt => opt.MapFrom(src => src.EndTime.HasValue
                        ? src.EndTime.Value.ToString("HH:mm")
                        : null))
                .ReverseMap()
                .ForMember(dest => dest.StartTime,
                    opt => opt.MapFrom(src =>
                        string.IsNullOrEmpty(src.StartTime)
                            ? (TimeOnly?)null
                            : TimeOnly.ParseExact(src.StartTime, "HH:mm")))
                .ForMember(dest => dest.EndTime,
                    opt => opt.MapFrom(src =>
                        string.IsNullOrEmpty(src.EndTime)
                            ? (TimeOnly?)null
                            : TimeOnly.ParseExact(src.EndTime, "HH:mm")));


            CreateMap<Player, GetPlayerDTO>()
           .ForMember(dest => dest.StartTime,
               opt => opt.MapFrom(src => src.StartTime.HasValue
                   ? src.StartTime.Value.ToString("HH:mm")
                   : null))
           .ForMember(dest => dest.EndTime,
               opt => opt.MapFrom(src => src.EndTime.HasValue
                   ? src.EndTime.Value.ToString("HH:mm")
                   : null))
           .ReverseMap()
           .ForMember(dest => dest.StartTime,
               opt => opt.MapFrom(src =>
                   string.IsNullOrEmpty(src.StartTime)
                       ? (TimeOnly?)null
                       : TimeOnly.ParseExact(src.StartTime, "HH:mm")))
           .ForMember(dest => dest.EndTime,
               opt => opt.MapFrom(src =>
                   string.IsNullOrEmpty(src.EndTime)
                       ? (TimeOnly?)null
                       : TimeOnly.ParseExact(src.EndTime, "HH:mm")));

            CreateMap<PostMainPlayerDTo, PostPlayerGameAccessDTO>().ReverseMap();
            CreateMap<Word, GetWordsDTO>()
                .ForMember(dest => dest.MailboxId, opt => opt.MapFrom(src => src.MailboxWords.FirstOrDefault().MailboxId))
                .ReverseMap();
        }
    }
}
