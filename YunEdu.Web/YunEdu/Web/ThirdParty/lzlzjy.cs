using System;
using System.Linq;
using System.Text;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;

namespace YunEdu.Web.ThirdParty
{
	// Token: 0x02000232 RID: 562
	public class lzlzjy : AdminCommonJC
	{
		// Token: 0x06001079 RID: 4217 RVA: 0x001510A4 File Offset: 0x0014F2A4
		protected void Page_Load(object sender, EventArgs e)
		{
			if (int.Parse(base.RoleLevel.Max<string>()) < 3)
			{
				throw new Exception("您的账号级别没有开放认证！");
			}
			if (base.Request.QueryString["action"] == "check")
			{
				this.Check();
				return;
			}
		}

		// Token: 0x0600107A RID: 4218 RVA: 0x001510F8 File Offset: 0x0014F2F8
		private void Check()
		{
			string apiKey = "jyy@2013asdfasfase15260i";
			string userName = base.UserName;
			string userPwd = this.GetUserPwd(base.UserId);
			string text = DESEncrypt.Decrypt(base.Request.Cookies["UserCName"].Value);
			string userRole = this.GetUserRole();
			string text2 = "";
			string text3 = "";
			string text4 = "";
			if (userRole == "1")
			{
				text2 = this.GetRelationAccount(base.UserId);
			}
			if (!string.IsNullOrWhiteSpace(base.modelAreaUser.ColumnPath))
			{
				text3 = this.GetAreaName(base.modelAreaUser.AreaName, base.modelAreaUser.ColumnPath);
				text4 = this.GetSchoolName(base.modelAreaUser.AreaName, base.modelAreaUser.ColumnPath);
			}
			string str = string.Format("{{\"appId\":\"BYXMCjf2Kx\",\"userAccount\":\"{0}\",\"password\":\"{1}\",\"userName\":\"{2}\",\"userRole\":\"{3}\",\"type\":\"2\",\"relationAccount\":\"{4}\",\"areaName\":\"{5}\",\"schoolName\":\"{6}\"}}", new object[]
			{
				userName,
				userPwd,
				text,
				userRole,
				text2,
				text3,
				text4
			});
			string s = string.Format("http://118.180.7.198/treadstone-ifc/certificationSingle/login?paramsJson={0}", this.EncryptStr(apiKey, str));
			base.Response.Write(s);
			base.Response.End();
		}

		// Token: 0x0600107B RID: 4219 RVA: 0x00151238 File Offset: 0x0014F438
		private string EncryptStr(string apiKey, string str)
		{
			Encoding encoding = Encoding.GetEncoding("GBK");
			byte[] bytes = encoding.GetBytes(apiKey);
			string s = Convert.ToBase64String(bytes);
			byte[] key = Convert.FromBase64String(s);
			byte[] iv = new byte[]
			{
				1,
				2,
				3,
				4,
				5,
				6,
				7,
				8
			};
			byte[] bytes2 = encoding.GetBytes(str);
			byte[] bytes3 = DES3Encrypt.Des3EncodeECB(key, iv, bytes2);
			return DES3Encrypt.byteToHexStr(bytes3).ToLower();
		}

		// Token: 0x0600107C RID: 4220 RVA: 0x0015129C File Offset: 0x0014F49C
		private string GetUserPwd(string UserId)
		{
			YunEdu.BLL.aspnet_Membership aspnet_Membership = new YunEdu.BLL.aspnet_Membership();
			YunEdu.Model.aspnet_Membership model = aspnet_Membership.GetModel(new Guid(UserId));
			if (model != null)
			{
				return MD5Encrypt.MD5_32(DESEncrypt.Decrypt(model.DPassword, "t@oZh1#888~"));
			}
			throw new Exception("用户信息不正确！");
		}

		// Token: 0x0600107D RID: 4221 RVA: 0x001512EC File Offset: 0x0014F4EC
		private string GetUserRole()
		{
			string result;
			if (base.RoleLevel.Contains(8.ToString()) && base.RoleLevel.Contains(6.ToString()))
			{
				result = "3";
			}
			else if (base.RoleLevel.Contains(8.ToString()))
			{
				result = "1";
			}
			else if (base.RoleLevel.Contains(6.ToString()))
			{
				result = "2";
			}
			else if (base.RoleLevel.Contains(7.ToString()))
			{
				result = "0";
			}
			else
			{
				result = "2";
			}
			return result;
		}

		// Token: 0x0600107E RID: 4222 RVA: 0x00151398 File Offset: 0x0014F598
		private string GetRelationAccount(string UserId)
		{
			string result = "";
			Guid guid = Guid.Empty;
			YunEdu.BLL.JC_FamilyInfos jc_FamilyInfos = new YunEdu.BLL.JC_FamilyInfos();
			YunEdu.Model.JC_FamilyInfos modelByUserId = jc_FamilyInfos.GetModelByUserId(UserId);
			if (modelByUserId != null)
			{
				guid = modelByUserId.StudentId;
			}
			if (guid != Guid.Empty)
			{
				YunEdu.BLL.aspnet_Users aspnet_Users = new YunEdu.BLL.aspnet_Users();
				YunEdu.Model.aspnet_Users model = aspnet_Users.GetModel(guid);
				if (model != null)
				{
					result = model.UserName;
				}
			}
			return result;
		}

		// Token: 0x0600107F RID: 4223 RVA: 0x001513F4 File Offset: 0x0014F5F4
		private string GetAreaName(string areaName, string columnPath)
		{
			string result = areaName;
			string[] array = columnPath.Split(new char[]
			{
				'|'
			});
			if (array.Length >= 4)
			{
				int columnID = int.Parse(array[2]);
				YunEdu.BLL.BM_Areas bm_Areas = new YunEdu.BLL.BM_Areas();
				YunEdu.Model.BM_Areas model = bm_Areas.GetModel(columnID);
				if (model != null)
				{
					result = model.AreaName;
				}
			}
			return result;
		}

		// Token: 0x06001080 RID: 4224 RVA: 0x00151448 File Offset: 0x0014F648
		private string GetSchoolName(string areaName, string columnPath)
		{
			string result = "";
			string[] array = columnPath.Split(new char[]
			{
				'|'
			});
			if (array.Length >= 4)
			{
				result = areaName;
			}
			return result;
		}
	}
}
