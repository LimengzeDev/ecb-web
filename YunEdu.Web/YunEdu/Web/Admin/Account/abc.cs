using System;
using System.Data;
using System.Text;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Common.DEncrypt;
using YunEdu.DBUtility;

namespace YunEdu.Web.Admin.Account
{
	// Token: 0x02000002 RID: 2
	public class abc : Page
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		protected void Page_Load(object sender, EventArgs e)
		{
			this.txtEncryptKey.Text = "jyy@2013asdfasfase15260i";
		}

		// Token: 0x06000002 RID: 2 RVA: 0x00002064 File Offset: 0x00000264
		protected void Button1_Click(object sender, EventArgs e)
		{
			string sqlstring = "select * from  aspnet_RolesAuthority";
			DataSet dataSet = DbHelperSQL.Query(sqlstring, this.connstring);
			foreach (object obj in dataSet.Tables[0].Rows)
			{
				DataRow dataRow = (DataRow)obj;
				string[] array = dataRow["ModuleStr"].ToString().Split(new char[]
				{
					'|'
				});
				string sqlstring2;
				foreach (string text in array)
				{
					if (!string.IsNullOrWhiteSpace(text))
					{
						string strSql = string.Format("select count(*) from aspnet_Modules where AppId='{1}' and ModuleType=2 and ModuleId='{0}'", text, dataRow["AppId"].ToString());
						string strSql2 = string.Format("select count(*) from aspnet_Modules where AppId='{1}' and ModuleType=3 and ModuleId='{0}'", text, dataRow["AppId"].ToString());
						if (DbHelperSQL.Exists(strSql, this.connstring))
						{
							sqlstring2 = string.Format("update aspnet_RolesAuthority set ModuleStr=replace(ModuleStr,'|{0}|','|'),ModuleStrWelcome=isnull(ModuleStrWelcome,'')+'|{0}' where AppId='{1}' and RoleId='{2}' and ColumnId={3}", new object[]
							{
								text,
								dataRow["AppId"].ToString(),
								dataRow["RoleId"].ToString(),
								dataRow["ColumnId"].ToString()
							});
							DbHelperSQL.ExecuteSql(sqlstring2, this.connstring);
						}
						else if (DbHelperSQL.Exists(strSql2, this.connstring))
						{
							sqlstring2 = string.Format("update aspnet_RolesAuthority set ModuleStr=replace(ModuleStr,'|{0}|','|'),ModuleStrWelcomeSchool=isnull(ModuleStrWelcomeSchool,'')+'|{0}' where AppId='{1}' and RoleId='{2}' and ColumnId={3}", new object[]
							{
								text,
								dataRow["AppId"].ToString(),
								dataRow["RoleId"].ToString(),
								dataRow["ColumnId"].ToString()
							});
							DbHelperSQL.ExecuteSql(sqlstring2, this.connstring);
						}
					}
				}
				sqlstring2 = string.Format("update aspnet_RolesAuthority set ModuleStrWelcome=ModuleStrWelcome+'|' where AppId='{0}' and RoleId='{1}' and ColumnId={2} and isnull(ModuleStrWelcome,'')<>'' ", dataRow["AppId"].ToString(), dataRow["RoleId"].ToString(), dataRow["ColumnId"].ToString());
				DbHelperSQL.ExecuteSql(sqlstring2, this.connstring);
				sqlstring2 = string.Format("update aspnet_RolesAuthority set ModuleStrWelcomeSchool=ModuleStrWelcomeSchool+'|' where AppId='{0}' and RoleId='{1}' and ColumnId={2} and isnull(ModuleStrWelcomeSchool,'')<>'' ", dataRow["AppId"].ToString(), dataRow["RoleId"].ToString(), dataRow["ColumnId"].ToString());
				DbHelperSQL.ExecuteSql(sqlstring2, this.connstring);
			}
		}

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000003 RID: 3 RVA: 0x00002300 File Offset: 0x00000500
		public string[] connstring
		{
			get
			{
				return new string[]
				{
					this.TextBox1.Text
				};
			}
		}

		// Token: 0x06000004 RID: 4 RVA: 0x00002330 File Offset: 0x00000530
		protected void btnEncrypt_Click(object sender, EventArgs e)
		{
			Encoding encoding = Encoding.GetEncoding("GBK");
			byte[] bytes = encoding.GetBytes(this.txtEncryptKey.Text.ToString());
			string s = Convert.ToBase64String(bytes);
			string s2 = this.txtOld.Text.Trim();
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
			byte[] bytes2 = encoding.GetBytes(s2);
			byte[] bytes3 = DES3Encrypt.Des3EncodeECB(key, iv, bytes2);
			this.txtNew.Text = DES3Encrypt.byteToHexStr(bytes3).ToLower();
		}

		// Token: 0x06000005 RID: 5 RVA: 0x000023C8 File Offset: 0x000005C8
		protected void btnDecrypt_Click(object sender, EventArgs e)
		{
			Encoding encoding = Encoding.GetEncoding("GBK");
			byte[] bytes = encoding.GetBytes(this.txtEncryptKey.Text.ToString());
			string s = Convert.ToBase64String(bytes);
			string hexString = this.txtNew.Text.Trim();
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
			byte[] data = DES3Encrypt.strToToHexByte(hexString);
			byte[] bytes2 = DES3Encrypt.Des3DecodeECB(key, iv, data);
			this.txtOld.Text = encoding.GetString(bytes2);
		}

		// Token: 0x04000001 RID: 1
		protected HtmlForm form1;

		// Token: 0x04000002 RID: 2
		protected TextBox TextBox1;

		// Token: 0x04000003 RID: 3
		protected Button Button1;

		// Token: 0x04000004 RID: 4
		protected TextBox txtOld;

		// Token: 0x04000005 RID: 5
		protected TextBox txtEncryptKey;

		// Token: 0x04000006 RID: 6
		protected Button btnEncrypt;

		// Token: 0x04000007 RID: 7
		protected Button btnDecrypt;

		// Token: 0x04000008 RID: 8
		protected TextBox txtNew;
	}
}
