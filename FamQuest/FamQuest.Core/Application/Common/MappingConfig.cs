// Copyright (C) FamQuest. All Rights Reserved.

using FamQuest.Core.Application.DTOs;
using FamQuest.Core.Domain.Entities;
using Mapster;

namespace FamQuest.Core.Application.Common
{
    public class MappingConfig : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            config.NewConfig<QuestItem, QuestResponseDto>()
                .Map(dest => dest.Status, src => src.Status.ToString())
                .Map(dest => dest.Type, src => src.Type.ToString());
        }
    }
}
