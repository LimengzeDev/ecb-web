using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.DBUtility;
using YunEdu.Model;

namespace YunEdu.DAL
{
	// Token: 0x0200000A RID: 10
	public class Cms_Sites_Users
	{
		// Token: 0x06000076 RID: 118 RVA: 0x0000BFE4 File Offset: 0x0000AFE4
		public bool Exists(Guid SiteUserId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@SiteUserId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = SiteUserId;
			int num2;
			int num = DbHelperSQL.RunProcedure("Cms_Sites_Users_Exists", array, out num2, null);
			return num == 1;
		}

		// Token: 0x06000077 RID: 119 RVA: 0x0000C048 File Offset: 0x0000B048
		public int Add(Cms_Sites_Users model)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@SiteUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SiteId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateDate", SqlDbType.DateTime),
				new SqlParameter("@IsAdmin", SqlDbType.Int, 4),
				new SqlParameter("@GroupId", SqlDbType.Int, 4),
				new SqlParameter("@PingFen", SqlDbType.Int, 4),
				new SqlParameter("@PingFenDate", SqlDbType.DateTime),
				new SqlParameter("@Achievement", SqlDbType.VarChar, 10),
				new SqlParameter("@UserName", SqlDbType.VarChar, 20),
				new SqlParameter("@CnName", SqlDbType.VarChar, 20),
				new SqlParameter("@Email", SqlDbType.VarChar, 20),
				new SqlParameter("@TelePhone", SqlDbType.VarChar, 20),
				new SqlParameter("@SchoolName", SqlDbType.VarChar, 50),
				new SqlParameter("@WenZhangShu", SqlDbType.Int, 4),
				new SqlParameter("@PingLunShu", SqlDbType.Int, 4),
				new SqlParameter("@BoKeShu", SqlDbType.Int, 4),
				new SqlParameter("@BBSNum1", SqlDbType.Int, 4),
				new SqlParameter("@BBSNum2", SqlDbType.Int, 4)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = Guid.NewGuid();
			array[2].Value = Guid.NewGuid();
			array[3].Value = model.CreateDate;
			array[4].Value = model.IsAdmin;
			array[5].Value = model.GroupId;
			array[6].Value = model.PingFen;
			array[7].Value = model.PingFenDate;
			array[8].Value = model.Achievement;
			array[9].Value = model.UserName;
			array[10].Value = model.CnName;
			array[11].Value = model.Email;
			array[12].Value = model.TelePhone;
			array[13].Value = model.SchoolName;
			array[14].Value = model.WenZhangShu;
			array[15].Value = model.PingLunShu;
			array[16].Value = model.BoKeShu;
			array[17].Value = model.BBSNum1;
			array[18].Value = model.BBSNum2;
			int num;
			return DbHelperSQL.RunProcedure("Cms_Sites_Users_ADD", array, out num, null);
		}

		// Token: 0x06000078 RID: 120 RVA: 0x0000C310 File Offset: 0x0000B310
		public bool Update(Cms_Sites_Users model)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@SiteUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SiteId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateDate", SqlDbType.DateTime),
				new SqlParameter("@IsAdmin", SqlDbType.Int, 4),
				new SqlParameter("@GroupId", SqlDbType.Int, 4),
				new SqlParameter("@PingFen", SqlDbType.Int, 4),
				new SqlParameter("@PingFenDate", SqlDbType.DateTime),
				new SqlParameter("@Achievement", SqlDbType.VarChar, 10),
				new SqlParameter("@UserName", SqlDbType.VarChar, 20),
				new SqlParameter("@CnName", SqlDbType.VarChar, 20),
				new SqlParameter("@Email", SqlDbType.VarChar, 20),
				new SqlParameter("@TelePhone", SqlDbType.VarChar, 20),
				new SqlParameter("@SchoolName", SqlDbType.VarChar, 50),
				new SqlParameter("@WenZhangShu", SqlDbType.Int, 4),
				new SqlParameter("@PingLunShu", SqlDbType.Int, 4),
				new SqlParameter("@BoKeShu", SqlDbType.Int, 4),
				new SqlParameter("@BBSNum1", SqlDbType.Int, 4),
				new SqlParameter("@BBSNum2", SqlDbType.Int, 4)
			};
			array[0].Value = model.SiteUserId;
			array[1].Value = model.UserId;
			array[2].Value = model.SiteId;
			array[3].Value = model.CreateDate;
			array[4].Value = model.IsAdmin;
			array[5].Value = model.GroupId;
			array[6].Value = model.PingFen;
			array[7].Value = model.PingFenDate;
			array[8].Value = model.Achievement;
			array[9].Value = model.UserName;
			array[10].Value = model.CnName;
			array[11].Value = model.Email;
			array[12].Value = model.TelePhone;
			array[13].Value = model.SchoolName;
			array[14].Value = model.WenZhangShu;
			array[15].Value = model.PingLunShu;
			array[16].Value = model.BoKeShu;
			array[17].Value = model.BBSNum1;
			array[18].Value = model.BBSNum2;
			DbHelperSQL.RunProcedure("Cms_Sites_Users_Update", array, out num, null);
			return num > 0;
		}

		// Token: 0x06000079 RID: 121 RVA: 0x0000C5F0 File Offset: 0x0000B5F0
		public bool Delete(Guid SiteUserId)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@SiteUserId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = SiteUserId;
			DbHelperSQL.RunProcedure("Cms_Sites_Users_Delete", array, out num, null);
			return num > 0;
		}

		// Token: 0x0600007A RID: 122 RVA: 0x0000C650 File Offset: 0x0000B650
		public bool DeleteList(string SiteUserIdlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from Cms_Sites_Users ");
			stringBuilder.Append(" where SiteUserId in (" + SiteUserIdlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x0600007B RID: 123 RVA: 0x0000C6AC File Offset: 0x0000B6AC
		public Cms_Sites_Users GetModel(Guid SiteUserId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@SiteUserId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = SiteUserId;
			Cms_Sites_Users cms_Sites_Users = new Cms_Sites_Users();
			DataSet dataSet = DbHelperSQL.RunProcedure("Cms_Sites_Users_GetModel", array, "ds", null);
			Cms_Sites_Users result;
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				if (dataSet.Tables[0].Rows[0]["SiteUserId"] != null && dataSet.Tables[0].Rows[0]["SiteUserId"].ToString() != "")
				{
					cms_Sites_Users.SiteUserId = new Guid(dataSet.Tables[0].Rows[0]["SiteUserId"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["UserId"] != null && dataSet.Tables[0].Rows[0]["UserId"].ToString() != "")
				{
					cms_Sites_Users.UserId = new Guid(dataSet.Tables[0].Rows[0]["UserId"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["SiteId"] != null && dataSet.Tables[0].Rows[0]["SiteId"].ToString() != "")
				{
					cms_Sites_Users.SiteId = new Guid(dataSet.Tables[0].Rows[0]["SiteId"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["CreateDate"] != null && dataSet.Tables[0].Rows[0]["CreateDate"].ToString() != "")
				{
					cms_Sites_Users.CreateDate = new DateTime?(DateTime.Parse(dataSet.Tables[0].Rows[0]["CreateDate"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["IsAdmin"] != null && dataSet.Tables[0].Rows[0]["IsAdmin"].ToString() != "")
				{
					cms_Sites_Users.IsAdmin = new int?(int.Parse(dataSet.Tables[0].Rows[0]["IsAdmin"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["GroupId"] != null && dataSet.Tables[0].Rows[0]["GroupId"].ToString() != "")
				{
					cms_Sites_Users.GroupId = new int?(int.Parse(dataSet.Tables[0].Rows[0]["GroupId"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["PingFen"] != null && dataSet.Tables[0].Rows[0]["PingFen"].ToString() != "")
				{
					cms_Sites_Users.PingFen = new int?(int.Parse(dataSet.Tables[0].Rows[0]["PingFen"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["PingFenDate"] != null && dataSet.Tables[0].Rows[0]["PingFenDate"].ToString() != "")
				{
					cms_Sites_Users.PingFenDate = new DateTime?(DateTime.Parse(dataSet.Tables[0].Rows[0]["PingFenDate"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["Achievement"] != null && dataSet.Tables[0].Rows[0]["Achievement"].ToString() != "")
				{
					cms_Sites_Users.Achievement = dataSet.Tables[0].Rows[0]["Achievement"].ToString();
				}
				if (dataSet.Tables[0].Rows[0]["UserName"] != null && dataSet.Tables[0].Rows[0]["UserName"].ToString() != "")
				{
					cms_Sites_Users.UserName = dataSet.Tables[0].Rows[0]["UserName"].ToString();
				}
				if (dataSet.Tables[0].Rows[0]["CnName"] != null && dataSet.Tables[0].Rows[0]["CnName"].ToString() != "")
				{
					cms_Sites_Users.CnName = dataSet.Tables[0].Rows[0]["CnName"].ToString();
				}
				if (dataSet.Tables[0].Rows[0]["Email"] != null && dataSet.Tables[0].Rows[0]["Email"].ToString() != "")
				{
					cms_Sites_Users.Email = dataSet.Tables[0].Rows[0]["Email"].ToString();
				}
				if (dataSet.Tables[0].Rows[0]["TelePhone"] != null && dataSet.Tables[0].Rows[0]["TelePhone"].ToString() != "")
				{
					cms_Sites_Users.TelePhone = dataSet.Tables[0].Rows[0]["TelePhone"].ToString();
				}
				if (dataSet.Tables[0].Rows[0]["SchoolName"] != null && dataSet.Tables[0].Rows[0]["SchoolName"].ToString() != "")
				{
					cms_Sites_Users.SchoolName = dataSet.Tables[0].Rows[0]["SchoolName"].ToString();
				}
				if (dataSet.Tables[0].Rows[0]["WenZhangShu"] != null && dataSet.Tables[0].Rows[0]["WenZhangShu"].ToString() != "")
				{
					cms_Sites_Users.WenZhangShu = new int?(int.Parse(dataSet.Tables[0].Rows[0]["WenZhangShu"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["PingLunShu"] != null && dataSet.Tables[0].Rows[0]["PingLunShu"].ToString() != "")
				{
					cms_Sites_Users.PingLunShu = new int?(int.Parse(dataSet.Tables[0].Rows[0]["PingLunShu"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["BoKeShu"] != null && dataSet.Tables[0].Rows[0]["BoKeShu"].ToString() != "")
				{
					cms_Sites_Users.BoKeShu = new int?(int.Parse(dataSet.Tables[0].Rows[0]["BoKeShu"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["BBSNum1"] != null && dataSet.Tables[0].Rows[0]["BBSNum1"].ToString() != "")
				{
					cms_Sites_Users.BBSNum1 = new int?(int.Parse(dataSet.Tables[0].Rows[0]["BBSNum1"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["BBSNum2"] != null && dataSet.Tables[0].Rows[0]["BBSNum2"].ToString() != "")
				{
					cms_Sites_Users.BBSNum2 = new int?(int.Parse(dataSet.Tables[0].Rows[0]["BBSNum2"].ToString()));
				}
				result = cms_Sites_Users;
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x0600007C RID: 124 RVA: 0x0000D240 File Offset: 0x0000C240
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select SiteUserId,UserId,SiteId,CreateDate,IsAdmin,GroupId,PingFen,PingFenDate,Achievement,UserName,CnName,Email,TelePhone,SchoolName,WenZhangShu,PingLunShu,BoKeShu,BBSNum1,BBSNum2 ");
			stringBuilder.Append(" FROM Cms_Sites_Users ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600007D RID: 125 RVA: 0x0000D2A8 File Offset: 0x0000C2A8
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" SiteUserId,UserId,SiteId,CreateDate,IsAdmin,GroupId,PingFen,PingFenDate,Achievement,UserName,CnName,Email,TelePhone,SchoolName,WenZhangShu,PingLunShu,BoKeShu,BBSNum1,BBSNum2 ");
			stringBuilder.Append(" FROM Cms_Sites_Users ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600007E RID: 126 RVA: 0x0000D354 File Offset: 0x0000C354
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM Cms_Sites_Users ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), null);
			int result;
			if (single == null)
			{
				result = 0;
			}
			else
			{
				result = Convert.ToInt32(single);
			}
			return result;
		}

		// Token: 0x0600007F RID: 127 RVA: 0x0000D3C8 File Offset: 0x0000C3C8
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT * FROM ( ");
			stringBuilder.Append(" SELECT ROW_NUMBER() OVER (");
			if (!string.IsNullOrEmpty(orderby.Trim()))
			{
				stringBuilder.Append("order by T." + orderby);
			}
			else
			{
				stringBuilder.Append("order by T.SiteUserId desc");
			}
			stringBuilder.Append(")AS Row, T.*  from Cms_Sites_Users T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}
	}
}
