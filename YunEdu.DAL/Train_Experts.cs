using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.DBUtility;
using YunEdu.Model;

namespace YunEdu.DAL
{
	// Token: 0x02000029 RID: 41
	public class Train_Experts
	{
		// Token: 0x06000220 RID: 544 RVA: 0x0002890C File Offset: 0x0002790C
		public bool Exists(Guid ExpertID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ExpertID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ExpertID;
			int num2;
			int num = DbHelperSQL.RunProcedure("Train_Experts_Exists", array, out num2, null);
			return num == 1;
		}

		// Token: 0x06000221 RID: 545 RVA: 0x00028970 File Offset: 0x00027970
		public void Add(Train_Experts model)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ExpertID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ExpertName", SqlDbType.NVarChar, 50),
				new SqlParameter("@ExpertNo", SqlDbType.VarChar, 20),
				new SqlParameter("@ExpertPwd", SqlDbType.VarChar, 100),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Sex", SqlDbType.NVarChar, 2),
				new SqlParameter("@ExperSummary", SqlDbType.Text),
				new SqlParameter("@IdCard", SqlDbType.VarChar, 200),
				new SqlParameter("@ExperPeriod", SqlDbType.NVarChar, 20),
				new SqlParameter("@ExperSubject", SqlDbType.NVarChar, 100),
				new SqlParameter("@ExperResearch", SqlDbType.NVarChar, 500),
				new SqlParameter("@OrgID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@ColumnPath", SqlDbType.VarChar, 500),
				new SqlParameter("@IsSendCheck", SqlDbType.Bit, 1),
				new SqlParameter("@SendCheckTime", SqlDbType.DateTime),
				new SqlParameter("@SendCheckBy", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@IsPassed", SqlDbType.Bit, 1),
				new SqlParameter("@PassTime", SqlDbType.DateTime),
				new SqlParameter("@PassBy", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@Mobile", SqlDbType.VarChar, 50),
				new SqlParameter("@Telephone", SqlDbType.VarChar, 50),
				new SqlParameter("@UserPhoto", SqlDbType.VarChar, 200),
				new SqlParameter("@Address", SqlDbType.VarChar, 200),
				new SqlParameter("@PostCode", SqlDbType.VarChar, 20),
				new SqlParameter("@Version", SqlDbType.Int, 4),
				new SqlParameter("@Postion", SqlDbType.VarChar, 100),
				new SqlParameter("@Email", SqlDbType.VarChar, 50),
				new SqlParameter("@Birthday", SqlDbType.DateTime),
				new SqlParameter("@Degree", SqlDbType.VarChar, 50),
				new SqlParameter("@Major", SqlDbType.VarChar, 50)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.ExpertName;
			array[2].Value = model.ExpertNo;
			array[3].Value = model.ExpertPwd;
			array[4].Value = Guid.NewGuid();
			array[5].Value = model.Sex;
			array[6].Value = model.ExperSummary;
			array[7].Value = model.IdCard;
			array[8].Value = model.ExperPeriod;
			array[9].Value = model.ExperSubject;
			array[10].Value = model.ExperResearch;
			array[11].Value = Guid.NewGuid();
			array[12].Value = model.CreateTime;
			array[13].Value = model.ColumnPath;
			array[14].Value = model.IsSendCheck;
			array[15].Value = model.SendCheckTime;
			array[16].Value = Guid.NewGuid();
			array[17].Value = model.IsPassed;
			array[18].Value = model.PassTime;
			array[19].Value = Guid.NewGuid();
			array[20].Value = model.ColumnId;
			array[21].Value = model.Mobile;
			array[22].Value = model.Telephone;
			array[23].Value = model.UserPhoto;
			array[24].Value = model.Address;
			array[25].Value = model.PostCode;
			array[26].Value = model.Version;
			array[27].Value = model.Postion;
			array[28].Value = model.Email;
			array[29].Value = model.Birthday;
			array[30].Value = model.Degree;
			array[31].Value = model.Major;
			int num;
			DbHelperSQL.RunProcedure("Train_Experts_ADD", array, out num, null);
		}

		// Token: 0x06000222 RID: 546 RVA: 0x00028DFC File Offset: 0x00027DFC
		public bool Update(Train_Experts model)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ExpertID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ExpertName", SqlDbType.NVarChar, 50),
				new SqlParameter("@ExpertNo", SqlDbType.VarChar, 20),
				new SqlParameter("@ExpertPwd", SqlDbType.VarChar, 100),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Sex", SqlDbType.NVarChar, 2),
				new SqlParameter("@ExperSummary", SqlDbType.Text),
				new SqlParameter("@IdCard", SqlDbType.VarChar, 200),
				new SqlParameter("@ExperPeriod", SqlDbType.NVarChar, 20),
				new SqlParameter("@ExperSubject", SqlDbType.NVarChar, 100),
				new SqlParameter("@ExperResearch", SqlDbType.NVarChar, 500),
				new SqlParameter("@OrgID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@ColumnPath", SqlDbType.VarChar, 500),
				new SqlParameter("@IsSendCheck", SqlDbType.Bit, 1),
				new SqlParameter("@SendCheckTime", SqlDbType.DateTime),
				new SqlParameter("@SendCheckBy", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@IsPassed", SqlDbType.Bit, 1),
				new SqlParameter("@PassTime", SqlDbType.DateTime),
				new SqlParameter("@PassBy", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@Mobile", SqlDbType.VarChar, 50),
				new SqlParameter("@Telephone", SqlDbType.VarChar, 50),
				new SqlParameter("@UserPhoto", SqlDbType.VarChar, 200),
				new SqlParameter("@Address", SqlDbType.VarChar, 200),
				new SqlParameter("@PostCode", SqlDbType.VarChar, 20),
				new SqlParameter("@Version", SqlDbType.Int, 4),
				new SqlParameter("@Postion", SqlDbType.VarChar, 100),
				new SqlParameter("@Email", SqlDbType.VarChar, 50),
				new SqlParameter("@Birthday", SqlDbType.DateTime),
				new SqlParameter("@Degree", SqlDbType.VarChar, 50),
				new SqlParameter("@Major", SqlDbType.VarChar, 50)
			};
			array[0].Value = model.ExpertID;
			array[1].Value = model.ExpertName;
			array[2].Value = model.ExpertNo;
			array[3].Value = model.ExpertPwd;
			array[4].Value = model.UserId;
			array[5].Value = model.Sex;
			array[6].Value = model.ExperSummary;
			array[7].Value = model.IdCard;
			array[8].Value = model.ExperPeriod;
			array[9].Value = model.ExperSubject;
			array[10].Value = model.ExperResearch;
			array[11].Value = model.OrgID;
			array[12].Value = model.CreateTime;
			array[13].Value = model.ColumnPath;
			array[14].Value = model.IsSendCheck;
			array[15].Value = model.SendCheckTime;
			array[16].Value = model.SendCheckBy;
			array[17].Value = model.IsPassed;
			array[18].Value = model.PassTime;
			array[19].Value = model.PassBy;
			array[20].Value = model.ColumnId;
			array[21].Value = model.Mobile;
			array[22].Value = model.Telephone;
			array[23].Value = model.UserPhoto;
			array[24].Value = model.Address;
			array[25].Value = model.PostCode;
			array[26].Value = model.Version;
			array[27].Value = model.Postion;
			array[28].Value = model.Email;
			array[29].Value = model.Birthday;
			array[30].Value = model.Degree;
			array[31].Value = model.Major;
			DbHelperSQL.RunProcedure("Train_Experts_Update", array, out num, null);
			return num > 0;
		}

		// Token: 0x06000223 RID: 547 RVA: 0x000292A4 File Offset: 0x000282A4
		public bool Delete(Guid ExpertID)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ExpertID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ExpertID;
			DbHelperSQL.RunProcedure("Train_Experts_Delete", array, out num, null);
			return num > 0;
		}

		// Token: 0x06000224 RID: 548 RVA: 0x00029304 File Offset: 0x00028304
		public bool DeleteList(string ExpertIDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from Train_Experts ");
			stringBuilder.Append(" where ExpertID in (" + ExpertIDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000225 RID: 549 RVA: 0x00029360 File Offset: 0x00028360
		public Train_Experts GetModel(Guid ExpertID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ExpertID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ExpertID;
			Train_Experts train_Experts = new Train_Experts();
			DataSet dataSet = DbHelperSQL.RunProcedure("Train_Experts_GetModel", array, "ds", null);
			Train_Experts result;
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				if (dataSet.Tables[0].Rows[0]["ExpertID"] != null && dataSet.Tables[0].Rows[0]["ExpertID"].ToString() != "")
				{
					train_Experts.ExpertID = new Guid(dataSet.Tables[0].Rows[0]["ExpertID"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["ExpertName"] != null && dataSet.Tables[0].Rows[0]["ExpertName"].ToString() != "")
				{
					train_Experts.ExpertName = dataSet.Tables[0].Rows[0]["ExpertName"].ToString();
				}
				if (dataSet.Tables[0].Rows[0]["ExpertNo"] != null && dataSet.Tables[0].Rows[0]["ExpertNo"].ToString() != "")
				{
					train_Experts.ExpertNo = dataSet.Tables[0].Rows[0]["ExpertNo"].ToString();
				}
				if (dataSet.Tables[0].Rows[0]["ExpertPwd"] != null && dataSet.Tables[0].Rows[0]["ExpertPwd"].ToString() != "")
				{
					train_Experts.ExpertPwd = dataSet.Tables[0].Rows[0]["ExpertPwd"].ToString();
				}
				if (dataSet.Tables[0].Rows[0]["UserId"] != null && dataSet.Tables[0].Rows[0]["UserId"].ToString() != "")
				{
					train_Experts.UserId = new Guid(dataSet.Tables[0].Rows[0]["UserId"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["Sex"] != null && dataSet.Tables[0].Rows[0]["Sex"].ToString() != "")
				{
					train_Experts.Sex = dataSet.Tables[0].Rows[0]["Sex"].ToString();
				}
				if (dataSet.Tables[0].Rows[0]["ExperSummary"] != null && dataSet.Tables[0].Rows[0]["ExperSummary"].ToString() != "")
				{
					train_Experts.ExperSummary = dataSet.Tables[0].Rows[0]["ExperSummary"].ToString();
				}
				if (dataSet.Tables[0].Rows[0]["IdCard"] != null && dataSet.Tables[0].Rows[0]["IdCard"].ToString() != "")
				{
					train_Experts.IdCard = dataSet.Tables[0].Rows[0]["IdCard"].ToString();
				}
				if (dataSet.Tables[0].Rows[0]["ExperPeriod"] != null && dataSet.Tables[0].Rows[0]["ExperPeriod"].ToString() != "")
				{
					train_Experts.ExperPeriod = dataSet.Tables[0].Rows[0]["ExperPeriod"].ToString();
				}
				if (dataSet.Tables[0].Rows[0]["ExperSubject"] != null && dataSet.Tables[0].Rows[0]["ExperSubject"].ToString() != "")
				{
					train_Experts.ExperSubject = dataSet.Tables[0].Rows[0]["ExperSubject"].ToString();
				}
				if (dataSet.Tables[0].Rows[0]["ExperResearch"] != null && dataSet.Tables[0].Rows[0]["ExperResearch"].ToString() != "")
				{
					train_Experts.ExperResearch = dataSet.Tables[0].Rows[0]["ExperResearch"].ToString();
				}
				if (dataSet.Tables[0].Rows[0]["OrgID"] != null && dataSet.Tables[0].Rows[0]["OrgID"].ToString() != "")
				{
					train_Experts.OrgID = new Guid(dataSet.Tables[0].Rows[0]["OrgID"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["CreateTime"] != null && dataSet.Tables[0].Rows[0]["CreateTime"].ToString() != "")
				{
					train_Experts.CreateTime = new DateTime?(DateTime.Parse(dataSet.Tables[0].Rows[0]["CreateTime"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["ColumnPath"] != null && dataSet.Tables[0].Rows[0]["ColumnPath"].ToString() != "")
				{
					train_Experts.ColumnPath = dataSet.Tables[0].Rows[0]["ColumnPath"].ToString();
				}
				if (dataSet.Tables[0].Rows[0]["IsSendCheck"] != null && dataSet.Tables[0].Rows[0]["IsSendCheck"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsSendCheck"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsSendCheck"].ToString().ToLower() == "true")
					{
						train_Experts.IsSendCheck = new bool?(true);
					}
					else
					{
						train_Experts.IsSendCheck = new bool?(false);
					}
				}
				if (dataSet.Tables[0].Rows[0]["SendCheckTime"] != null && dataSet.Tables[0].Rows[0]["SendCheckTime"].ToString() != "")
				{
					train_Experts.SendCheckTime = new DateTime?(DateTime.Parse(dataSet.Tables[0].Rows[0]["SendCheckTime"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["SendCheckBy"] != null && dataSet.Tables[0].Rows[0]["SendCheckBy"].ToString() != "")
				{
					train_Experts.SendCheckBy = new Guid(dataSet.Tables[0].Rows[0]["SendCheckBy"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["IsPassed"] != null && dataSet.Tables[0].Rows[0]["IsPassed"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsPassed"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsPassed"].ToString().ToLower() == "true")
					{
						train_Experts.IsPassed = new bool?(true);
					}
					else
					{
						train_Experts.IsPassed = new bool?(false);
					}
				}
				if (dataSet.Tables[0].Rows[0]["PassTime"] != null && dataSet.Tables[0].Rows[0]["PassTime"].ToString() != "")
				{
					train_Experts.PassTime = new DateTime?(DateTime.Parse(dataSet.Tables[0].Rows[0]["PassTime"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["PassBy"] != null && dataSet.Tables[0].Rows[0]["PassBy"].ToString() != "")
				{
					train_Experts.PassBy = new Guid(dataSet.Tables[0].Rows[0]["PassBy"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["ColumnId"] != null && dataSet.Tables[0].Rows[0]["ColumnId"].ToString() != "")
				{
					train_Experts.ColumnId = new int?(int.Parse(dataSet.Tables[0].Rows[0]["ColumnId"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["Mobile"] != null && dataSet.Tables[0].Rows[0]["Mobile"].ToString() != "")
				{
					train_Experts.Mobile = dataSet.Tables[0].Rows[0]["Mobile"].ToString();
				}
				if (dataSet.Tables[0].Rows[0]["Telephone"] != null && dataSet.Tables[0].Rows[0]["Telephone"].ToString() != "")
				{
					train_Experts.Telephone = dataSet.Tables[0].Rows[0]["Telephone"].ToString();
				}
				if (dataSet.Tables[0].Rows[0]["UserPhoto"] != null && dataSet.Tables[0].Rows[0]["UserPhoto"].ToString() != "")
				{
					train_Experts.UserPhoto = dataSet.Tables[0].Rows[0]["UserPhoto"].ToString();
				}
				if (dataSet.Tables[0].Rows[0]["Address"] != null && dataSet.Tables[0].Rows[0]["Address"].ToString() != "")
				{
					train_Experts.Address = dataSet.Tables[0].Rows[0]["Address"].ToString();
				}
				if (dataSet.Tables[0].Rows[0]["PostCode"] != null && dataSet.Tables[0].Rows[0]["PostCode"].ToString() != "")
				{
					train_Experts.PostCode = dataSet.Tables[0].Rows[0]["PostCode"].ToString();
				}
				if (dataSet.Tables[0].Rows[0]["Version"] != null && dataSet.Tables[0].Rows[0]["Version"].ToString() != "")
				{
					train_Experts.Version = new int?(int.Parse(dataSet.Tables[0].Rows[0]["Version"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["Postion"] != null && dataSet.Tables[0].Rows[0]["Postion"].ToString() != "")
				{
					train_Experts.Postion = dataSet.Tables[0].Rows[0]["Postion"].ToString();
				}
				if (dataSet.Tables[0].Rows[0]["Email"] != null && dataSet.Tables[0].Rows[0]["Email"].ToString() != "")
				{
					train_Experts.Email = dataSet.Tables[0].Rows[0]["Email"].ToString();
				}
				if (dataSet.Tables[0].Rows[0]["Birthday"] != null && dataSet.Tables[0].Rows[0]["Birthday"].ToString() != "")
				{
					train_Experts.Birthday = new DateTime?(DateTime.Parse(dataSet.Tables[0].Rows[0]["Birthday"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["Degree"] != null && dataSet.Tables[0].Rows[0]["Degree"].ToString() != "")
				{
					train_Experts.Degree = dataSet.Tables[0].Rows[0]["Degree"].ToString();
				}
				if (dataSet.Tables[0].Rows[0]["Major"] != null && dataSet.Tables[0].Rows[0]["Major"].ToString() != "")
				{
					train_Experts.Major = dataSet.Tables[0].Rows[0]["Major"].ToString();
				}
				result = train_Experts;
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06000226 RID: 550 RVA: 0x0002A6EC File Offset: 0x000296EC
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ExpertID,ExpertName,ExpertNo,ExpertPwd,UserId,Sex,ExperSummary,IdCard,ExperPeriod,ExperSubject,ExperResearch,OrgID,CreateTime,ColumnPath,IsSendCheck,SendCheckTime,SendCheckBy,IsPassed,PassTime,PassBy,ColumnId,Mobile,Telephone,UserPhoto,Address,PostCode,Version,Postion,Email,Birthday,Degree,Major ");
			stringBuilder.Append(" FROM Train_Experts ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000227 RID: 551 RVA: 0x0002A754 File Offset: 0x00029754
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" ExpertID,ExpertName,ExpertNo,ExpertPwd,UserId,Sex,ExperSummary,IdCard,ExperPeriod,ExperSubject,ExperResearch,OrgID,CreateTime,ColumnPath,IsSendCheck,SendCheckTime,SendCheckBy,IsPassed,PassTime,PassBy,ColumnId,Mobile,Telephone,UserPhoto,Address,PostCode,Version,Postion,Email,Birthday,Degree,Major ");
			stringBuilder.Append(" FROM Train_Experts ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000228 RID: 552 RVA: 0x0002A800 File Offset: 0x00029800
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM Train_Experts ");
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

		// Token: 0x06000229 RID: 553 RVA: 0x0002A874 File Offset: 0x00029874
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
				stringBuilder.Append("order by T.ExpertID desc");
			}
			stringBuilder.Append(")AS Row, T.*  from Train_Experts T ");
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
