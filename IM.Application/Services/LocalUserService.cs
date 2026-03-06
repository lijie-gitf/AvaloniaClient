using IM.Application.Dto;
using IM.Application.Inputs;
using IM.Application.IServices;
using IM.Model.Entity;
using IM.Sqlsugar.Db;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IM.Application.Services
{
    public class LocalUserService : ILocalUserService
    {
        readonly Repository<Users> _userRepository;

        public LocalUserService(Repository<Users> userRepository)
        {
            _userRepository=userRepository;
        }
        public  UserInfoDto GetUserById(long userId)
        {
            var userInfo = _userRepository.GetFirst(x=>x.UserId==userId);
            if (userInfo == null)
            {
                return null;
            }
            return new UserInfoDto
            {
                UserId=userInfo.UserId,
                NickName=userInfo.Nickname,
                RealName=userInfo.RealName,
                AvatarLocalPath = userInfo.AvatarLocalPath,
                AvatarUrl=userInfo.AvatarUrl,
                Email=userInfo.Email,
                PhoneNumber=userInfo.PhoneNumber,
                UserAccount=userInfo.UserAccount,
                Gender=userInfo.Gender
            };
        }

        public async Task<bool> UpdateAvatarAsync(long userId, string localAvatarPath,string serverAvatarPath)
        {
            var userInfo= await _userRepository.GetFirstAsync(x=>x.UserId==userId);
            userInfo.AvatarLocalPath = localAvatarPath;
            userInfo.AvatarUrl = serverAvatarPath;
            userInfo.LastUpdateTime = DateTime.Now;
           await _userRepository.UpdateAsync(userInfo);
            return true;
        }
        public async Task<bool> UpdateUserInfoAsync(long userId, UserInfoIntput intput)
        {
            var userInfo = await _userRepository.GetFirstAsync(x => x.UserId == userId);
            userInfo.RealName = intput.RealName;
            userInfo.Nickname = intput.NickName;
            userInfo.Email = intput.Email;
            userInfo.Gender= intput.Gender;
            userInfo.PhoneNumber = intput.Phone;
            userInfo.LastUpdateTime= DateTime.Now;
            await _userRepository.UpdateAsync(userInfo);
            return true;
        }
    }
}
