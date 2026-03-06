using AvaloniaClinet.Model;
using IM.Application.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AvaloniaClinet.Maps
{
    public static class UserInfoDtoMap
    {
        public static UserInfo Map(this UserInfoDto dto, UserInfo input)
        { 
          input.UserId=dto.UserId;
          input.NickName = dto.NickName;
          input.Password=dto.Password;
          input.Email=dto.Email;
          input.Phone=dto.PhoneNumber;
          input.AvatarLocalPath = dto.AvatarLocalPath;
          return input;
        }
    }
}
