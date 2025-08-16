using Application.Models;
using Application.Models.User;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Services.Identity.Oauth.Google
{
    public interface IGoogleService
    {
        public Task<BaseResponse<GoogleResponseData>> GoogleResponse();
    }
}
