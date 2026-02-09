using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using XSBD.Model;
using YunEdu.DBUtility;

namespace XSBD.BLL
{
	// Token: 0x02000004 RID: 4
	public class BD_Registration
	{
		// Token: 0x0600001C RID: 28 RVA: 0x00003368 File Offset: 0x00001568
		public bool Exists(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from BD_Registration");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x0600001D RID: 29 RVA: 0x000033D0 File Offset: 0x000015D0
		public bool Add(BD_Registration model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into BD_Registration(");
			stringBuilder.Append("Id,Name,ColumnId,ColumnPath,SchoolYear,RegistrationSms,RegisteredSms,AdmissionTips,IsEnable,Creator,CreateTime,GradeCode)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Id,@Name,@ColumnId,@ColumnPath,@SchoolYear,@RegistrationSms,@RegisteredSms,@AdmissionTips,@IsEnable,@Creator,@CreateTime,@GradeCode)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Name", SqlDbType.NVarChar, 50),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 50),
				new SqlParameter("@SchoolYear", SqlDbType.NVarChar, 10),
				new SqlParameter("@RegistrationSms", SqlDbType.NVarChar, -1),
				new SqlParameter("@RegisteredSms", SqlDbType.NVarChar, -1),
				new SqlParameter("@AdmissionTips", SqlDbType.NVarChar, -1),
				new SqlParameter("@IsEnable", SqlDbType.Bit, 1),
				new SqlParameter("@Creator", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@GradeCode", SqlDbType.NVarChar, 10)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.Name;
			array[2].Value = model.ColumnId;
			array[3].Value = model.ColumnPath;
			array[4].Value = model.SchoolYear;
			array[5].Value = model.RegistrationSms;
			array[6].Value = model.RegisteredSms;
			array[7].Value = model.AdmissionTips;
			array[8].Value = model.IsEnable;
			array[9].Value = model.Creator;
			array[10].Value = model.CreateTime;
			array[11].Value = model.GradeCode;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600001E RID: 30 RVA: 0x000035E8 File Offset: 0x000017E8
		public bool Update(BD_Registration model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update BD_Registration set ");
			stringBuilder.Append("Name=@Name,");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("SchoolYear=@SchoolYear,");
			stringBuilder.Append("RegistrationSms=@RegistrationSms,");
			stringBuilder.Append("RegisteredSms=@RegisteredSms,");
			stringBuilder.Append("AdmissionTips=@AdmissionTips,");
			stringBuilder.Append("IsEnable=@IsEnable,");
			stringBuilder.Append("Creator=@Creator,");
			stringBuilder.Append("CreateTime=@CreateTime,");
			stringBuilder.Append("GradeCode=@GradeCode");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Name", SqlDbType.NVarChar, 50),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 50),
				new SqlParameter("@SchoolYear", SqlDbType.NVarChar, 10),
				new SqlParameter("@RegistrationSms", SqlDbType.NVarChar, -1),
				new SqlParameter("@RegisteredSms", SqlDbType.NVarChar, -1),
				new SqlParameter("@AdmissionTips", SqlDbType.NVarChar, -1),
				new SqlParameter("@IsEnable", SqlDbType.Bit, 1),
				new SqlParameter("@Creator", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@GradeCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.Name;
			array[1].Value = model.ColumnId;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.SchoolYear;
			array[4].Value = model.RegistrationSms;
			array[5].Value = model.RegisteredSms;
			array[6].Value = model.AdmissionTips;
			array[7].Value = model.IsEnable;
			array[8].Value = model.Creator;
			array[9].Value = model.CreateTime;
			array[10].Value = model.GradeCode;
			array[11].Value = model.Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600001F RID: 31 RVA: 0x0000386C File Offset: 0x00001A6C
		public bool Delete(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from BD_Registration ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000020 RID: 32 RVA: 0x000038EC File Offset: 0x00001AEC
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from BD_Registration ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000021 RID: 33 RVA: 0x00003948 File Offset: 0x00001B48
		public BD_Registration GetModel(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,Name,ColumnId,ColumnPath,SchoolYear,RegistrationSms,RegisteredSms,AdmissionTips,IsEnable,Creator,CreateTime,GradeCode from BD_Registration ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			BD_Registration bd_Registration = new BD_Registration();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			BD_Registration result;
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				result = this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06000022 RID: 34 RVA: 0x00003A00 File Offset: 0x00001C00
		public BD_Registration DataRowToModel(DataRow row)
		{
			BD_Registration bd_Registration = new BD_Registration();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					bd_Registration.Id = new Guid(row["Id"].ToString());
				}
				if (row["Name"] != null)
				{
					bd_Registration.Name = row["Name"].ToString();
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					bd_Registration.ColumnId = new int?(int.Parse(row["ColumnId"].ToString()));
				}
				if (row["ColumnPath"] != null)
				{
					bd_Registration.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["SchoolYear"] != null)
				{
					bd_Registration.SchoolYear = row["SchoolYear"].ToString();
				}
				if (row["RegistrationSms"] != null)
				{
					bd_Registration.RegistrationSms = row["RegistrationSms"].ToString();
				}
				if (row["RegisteredSms"] != null)
				{
					bd_Registration.RegisteredSms = row["RegisteredSms"].ToString();
				}
				if (row["AdmissionTips"] != null)
				{
					bd_Registration.AdmissionTips = row["AdmissionTips"].ToString();
				}
				if (row["IsEnable"] != null && row["IsEnable"].ToString() != "")
				{
					if (row["IsEnable"].ToString() == "1" || row["IsEnable"].ToString().ToLower() == "true")
					{
						bd_Registration.IsEnable = true;
					}
					else
					{
						bd_Registration.IsEnable = false;
					}
				}
				if (row["Creator"] != null && row["Creator"].ToString() != "")
				{
					bd_Registration.Creator = new Guid(row["Creator"].ToString());
				}
				if (row["CreateTime"] != null && row["CreateTime"].ToString() != "")
				{
					bd_Registration.CreateTime = new DateTime?(DateTime.Parse(row["CreateTime"].ToString()));
				}
				if (row["GradeCode"] != null)
				{
					bd_Registration.GradeCode = row["GradeCode"].ToString();
				}
			}
			return bd_Registration;
		}

		// Token: 0x06000023 RID: 35 RVA: 0x00003D30 File Offset: 0x00001F30
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,Name,ColumnId,ColumnPath,SchoolYear,RegistrationSms,RegisteredSms,AdmissionTips,IsEnable,Creator,CreateTime,GradeCode ");
			stringBuilder.Append(" FROM BD_Registration ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000024 RID: 36 RVA: 0x00003D98 File Offset: 0x00001F98
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,Name,ColumnId,ColumnPath,SchoolYear,RegistrationSms,RegisteredSms,AdmissionTips,IsEnable,Creator,CreateTime,GradeCode ");
			stringBuilder.Append(" FROM BD_Registration ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000025 RID: 37 RVA: 0x00003E44 File Offset: 0x00002044
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM BD_Registration ");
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

		// Token: 0x06000026 RID: 38 RVA: 0x00003EB8 File Offset: 0x000020B8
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
				stringBuilder.Append("order by T.Id desc");
			}
			stringBuilder.Append(")AS Row, T.*  from BD_Registration T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000027 RID: 39 RVA: 0x00003F7C File Offset: 0x0000217C
		public bool UpdateEnableByColumnId(int ColumnId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("UPDATE BD_Registration ");
			stringBuilder.Append(" SET IsEnable=0 ");
			stringBuilder.Append(" where ColumnId=@ColumnId ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 14)
			};
			array[0].Value = ColumnId;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000028 RID: 40 RVA: 0x00004008 File Offset: 0x00002208
		public BD_Registration GetCurRegistration(int columnId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,Name,ColumnId,ColumnPath,SchoolYear,RegistrationSms,RegisteredSms,AdmissionTips,IsEnable,Creator,CreateTime,GradeCode from BD_Registration ");
			stringBuilder.Append(" where ColumnId=@ColumnId and IsEnable=1");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4)
			};
			array[0].Value = columnId;
			BD_Registration bd_Registration = new BD_Registration();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			BD_Registration result;
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				result = this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06000029 RID: 41 RVA: 0x000040C0 File Offset: 0x000022C0
		public bool DeleteStudentByRegistrationId(Guid RegistrationId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("DELETE FROM BD_StudentScore WHERE StudentId IN(SELECT Id FROM BD_StudentInfo WHERE RegistrationId='" + RegistrationId + "') ");
			stringBuilder.Append("DELETE FROM BD_FamilyInfos WHERE StudentId IN(SELECT Id FROM BD_StudentInfo WHERE RegistrationId='" + RegistrationId + "') ");
			stringBuilder.Append("DELETE FROM BD_StudentInfo WHERE RegistrationId='" + RegistrationId + "' ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}
	}
}
