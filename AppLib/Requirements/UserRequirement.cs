using Microsoft.AspNetCore.Authorization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mumcu.Auth.AppLib.Requirements
{
	public class UserRequirement : IAuthorizationRequirement
	{
		public string[] Roles { get; private set; }

		public UserRequirement(params string[] roles)
		{
			Roles = roles;
		}
	}
}
