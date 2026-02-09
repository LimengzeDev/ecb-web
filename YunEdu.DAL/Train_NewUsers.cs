using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.DBUtility;
using YunEdu.Model;

namespace YunEdu.DAL
{
	// Token: 0x02000012 RID: 18
	public class Train_NewUsers
	{
		// Token: 0x060000E2 RID: 226 RVA: 0x00012D14 File Offset: 0x00011D14
		public bool Exists(Guid TrainUserID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@TrainUserID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = TrainUserID;
			int num2;
			int num = DbHelperSQL.RunProcedure("Train_NewUsers_Exists", array, out num2, null);
			return num == 1;
		}

		// Token: 0x060000E3 RID: 227 RVA: 0x00012D78 File Offset: 0x00011D78
		public bool Add(Train_NewUsers model)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@TrainUserID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@CreateDate", SqlDbType.DateTime),
				new SqlParameter("@Achievement", SqlDbType.VarChar, 20),
				new SqlParameter("@IsOnline", SqlDbType.Bit, 1),
				new SqlParameter("@IsPassed", SqlDbType.Bit, 1),
				new SqlParameter("@PassedBy", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@PassTime", SqlDbType.DateTime),
				new SqlParameter("@IsDeny", SqlDbType.Bit, 1),
				new SqlParameter("@DenyReason", SqlDbType.NVarChar, 100),
				new SqlParameter("@OperatTime", SqlDbType.DateTime),
				new SqlParameter("@ColumnPath", SqlDbType.VarChar, 500),
				new SqlParameter("@CertId", SqlDbType.VarChar, 30),
				new SqlParameter("@ProjectId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CertIdPreFix", SqlDbType.VarChar, 30),
				new SqlParameter("@CertIdPreFixNo", SqlDbType.Int, 4),
				new SqlParameter("@IsChecked", SqlDbType.Bit, 1),
				new SqlParameter("@IsCheckedBy", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@IsCheckedTime", SqlDbType.DateTime),
				new SqlParameter("@IsCountyPassed", SqlDbType.Bit, 1),
				new SqlParameter("@IsCountyPassedTime", SqlDbType.DateTime),
				new SqlParameter("@IsCityPassed", SqlDbType.Bit, 1),
				new SqlParameter("@IsCityPassedTime", SqlDbType.DateTime),
				new SqlParameter("@IsOK", SqlDbType.Bit, 1),
				new SqlParameter("@IsOKTime", SqlDbType.DateTime),
				new SqlParameter("@TrainSubject", SqlDbType.VarChar, 50),
				new SqlParameter("@XueDuan", SqlDbType.VarChar, 10),
				new SqlParameter("@ModelId", SqlDbType.Int, 4),
				new SqlParameter("@UserTypeId", SqlDbType.Int, 4)
			};
			array[0].Value = model.TrainUserID;
			array[1].Value = model.UserId;
			array[2].Value = model.ColumnId;
			array[3].Value = model.CreateDate;
			array[4].Value = model.Achievement;
			array[5].Value = model.IsOnline;
			array[6].Value = model.IsPassed;
			array[7].Value = model.PassedBy;
			array[8].Value = model.PassTime;
			array[9].Value = model.IsDeny;
			array[10].Value = model.DenyReason;
			array[11].Value = model.OperatTime;
			array[12].Value = model.ColumnPath;
			array[13].Value = model.CertId;
			array[14].Value = model.ProjectId;
			array[15].Value = model.CertIdPreFix;
			array[16].Value = model.CertIdPreFixNo;
			array[17].Value = model.IsChecked;
			array[18].Value = model.IsCheckedBy;
			array[19].Value = model.IsCheckedTime;
			array[20].Value = model.IsCountyPassed;
			array[21].Value = model.IsCountyPassedTime;
			array[22].Value = model.IsCityPassed;
			array[23].Value = model.IsCityPassedTime;
			array[24].Value = model.IsOK;
			array[25].Value = model.IsOKTime;
			array[26].Value = model.TrainSubject;
			array[27].Value = model.XueDuan;
			array[28].Value = model.ModelId;
			array[29].Value = model.UserTypeId;
			int num;
			DbHelperSQL.RunProcedure("Train_NewUsers_ADD", array, out num, null);
			return num > 0;
		}

		// Token: 0x060000E4 RID: 228 RVA: 0x000131EC File Offset: 0x000121EC
		public bool Update(Train_NewUsers model)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@TrainUserID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@CreateDate", SqlDbType.DateTime),
				new SqlParameter("@Achievement", SqlDbType.VarChar, 20),
				new SqlParameter("@IsOnline", SqlDbType.Bit, 1),
				new SqlParameter("@IsPassed", SqlDbType.Bit, 1),
				new SqlParameter("@PassedBy", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@PassTime", SqlDbType.DateTime),
				new SqlParameter("@IsDeny", SqlDbType.Bit, 1),
				new SqlParameter("@DenyReason", SqlDbType.NVarChar, 100),
				new SqlParameter("@OperatTime", SqlDbType.DateTime),
				new SqlParameter("@ColumnPath", SqlDbType.VarChar, 500),
				new SqlParameter("@CertId", SqlDbType.VarChar, 30),
				new SqlParameter("@ProjectId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CertIdPreFix", SqlDbType.VarChar, 30),
				new SqlParameter("@CertIdPreFixNo", SqlDbType.Int, 4),
				new SqlParameter("@IsChecked", SqlDbType.Bit, 1),
				new SqlParameter("@IsCheckedBy", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@IsCheckedTime", SqlDbType.DateTime),
				new SqlParameter("@IsCountyPassed", SqlDbType.Bit, 1),
				new SqlParameter("@IsCountyPassedTime", SqlDbType.DateTime),
				new SqlParameter("@IsCityPassed", SqlDbType.Bit, 1),
				new SqlParameter("@IsCityPassedTime", SqlDbType.DateTime),
				new SqlParameter("@IsOK", SqlDbType.Bit, 1),
				new SqlParameter("@IsOKTime", SqlDbType.DateTime),
				new SqlParameter("@TrainSubject", SqlDbType.VarChar, 50),
				new SqlParameter("@XueDuan", SqlDbType.VarChar, 10),
				new SqlParameter("@ModelId", SqlDbType.Int, 4),
				new SqlParameter("@UserTypeId", SqlDbType.Int, 4)
			};
			array[0].Value = model.TrainUserID;
			array[1].Value = model.UserId;
			array[2].Value = model.ColumnId;
			array[3].Value = model.CreateDate;
			array[4].Value = model.Achievement;
			array[5].Value = model.IsOnline;
			array[6].Value = model.IsPassed;
			array[7].Value = model.PassedBy;
			array[8].Value = model.PassTime;
			array[9].Value = model.IsDeny;
			array[10].Value = model.DenyReason;
			array[11].Value = model.OperatTime;
			array[12].Value = model.ColumnPath;
			array[13].Value = model.CertId;
			array[14].Value = model.ProjectId;
			array[15].Value = model.CertIdPreFix;
			array[16].Value = model.CertIdPreFixNo;
			array[17].Value = model.IsChecked;
			array[18].Value = model.IsCheckedBy;
			array[19].Value = model.IsCheckedTime;
			array[20].Value = model.IsCountyPassed;
			array[21].Value = model.IsCountyPassedTime;
			array[22].Value = model.IsCityPassed;
			array[23].Value = model.IsCityPassedTime;
			array[24].Value = model.IsOK;
			array[25].Value = model.IsOKTime;
			array[26].Value = model.TrainSubject;
			array[27].Value = model.XueDuan;
			array[28].Value = model.ModelId;
			array[29].Value = model.UserTypeId;
			DbHelperSQL.RunProcedure("Train_NewUsers_Update", array, out num, null);
			return num > 0;
		}

		// Token: 0x060000E5 RID: 229 RVA: 0x00013664 File Offset: 0x00012664
		public bool Delete(Guid TrainUserID)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@TrainUserID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = TrainUserID;
			DbHelperSQL.RunProcedure("Train_NewUsers_Delete", array, out num, null);
			return num > 0;
		}

		// Token: 0x060000E6 RID: 230 RVA: 0x000136C4 File Offset: 0x000126C4
		public bool DeleteList(string TrainUserIDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from Train_NewUsers ");
			stringBuilder.Append(" where TrainUserID in (" + TrainUserIDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x060000E7 RID: 231 RVA: 0x00013720 File Offset: 0x00012720
		public Train_NewUsers GetModel(Guid TrainUserID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@TrainUserID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = TrainUserID;
			Train_NewUsers train_NewUsers = new Train_NewUsers();
			DataSet dataSet = DbHelperSQL.RunProcedure("Train_NewUsers_GetModel", array, "ds", null);
			Train_NewUsers result;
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

		// Token: 0x060000E8 RID: 232 RVA: 0x000137BC File Offset: 0x000127BC
		public Train_NewUsers GetModelUserIdProjectId(Guid UserID, Guid ProjectId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ProjectId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = UserID;
			array[1].Value = ProjectId;
			Train_NewUsers train_NewUsers = new Train_NewUsers();
			DataSet dataSet = DbHelperSQL.RunProcedure("Train_NewUsers_GetModelUserIdProjectId", array, "ds", null);
			Train_NewUsers result;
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

		// Token: 0x060000E9 RID: 233 RVA: 0x00013878 File Offset: 0x00012878
		public Train_NewUsers GetModelUserIdModelId(Guid UserID, int ModelId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ModelId", SqlDbType.Int, 16)
			};
			array[0].Value = UserID;
			array[1].Value = ModelId;
			Train_NewUsers train_NewUsers = new Train_NewUsers();
			DataSet dataSet = DbHelperSQL.RunProcedure("Train_NewUsers_GetModelUserIdModelId", array, "ds", null);
			Train_NewUsers result;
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

		// Token: 0x060000EA RID: 234 RVA: 0x00013934 File Offset: 0x00012934
		public Train_NewUsers DataRowToModel(DataRow row)
		{
			Train_NewUsers train_NewUsers = new Train_NewUsers();
			if (row != null)
			{
				if (row["TrainUserID"] != null && row["TrainUserID"].ToString() != "")
				{
					train_NewUsers.TrainUserID = new Guid(row["TrainUserID"].ToString());
				}
				if (row["UserId"] != null && row["UserId"].ToString() != "")
				{
					train_NewUsers.UserId = new Guid(row["UserId"].ToString());
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					train_NewUsers.ColumnId = new int?(int.Parse(row["ColumnId"].ToString()));
				}
				if (row["CreateDate"] != null && row["CreateDate"].ToString() != "")
				{
					train_NewUsers.CreateDate = new DateTime?(DateTime.Parse(row["CreateDate"].ToString()));
				}
				if (row["Achievement"] != null)
				{
					train_NewUsers.Achievement = row["Achievement"].ToString();
				}
				if (row["IsOnline"] != null && row["IsOnline"].ToString() != "")
				{
					if (row["IsOnline"].ToString() == "1" || row["IsOnline"].ToString().ToLower() == "true")
					{
						train_NewUsers.IsOnline = true;
					}
					else
					{
						train_NewUsers.IsOnline = false;
					}
				}
				if (row["IsPassed"] != null && row["IsPassed"].ToString() != "")
				{
					if (row["IsPassed"].ToString() == "1" || row["IsPassed"].ToString().ToLower() == "true")
					{
						train_NewUsers.IsPassed = true;
					}
					else
					{
						train_NewUsers.IsPassed = false;
					}
				}
				if (row["PassedBy"] != null && row["PassedBy"].ToString() != "")
				{
					train_NewUsers.PassedBy = new Guid(row["PassedBy"].ToString());
				}
				if (row["PassTime"] != null && row["PassTime"].ToString() != "")
				{
					train_NewUsers.PassTime = new DateTime?(DateTime.Parse(row["PassTime"].ToString()));
				}
				if (row["IsDeny"] != null && row["IsDeny"].ToString() != "")
				{
					if (row["IsDeny"].ToString() == "1" || row["IsDeny"].ToString().ToLower() == "true")
					{
						train_NewUsers.IsDeny = true;
					}
					else
					{
						train_NewUsers.IsDeny = false;
					}
				}
				if (row["DenyReason"] != null)
				{
					train_NewUsers.DenyReason = row["DenyReason"].ToString();
				}
				if (row["OperatTime"] != null && row["OperatTime"].ToString() != "")
				{
					train_NewUsers.OperatTime = new DateTime?(DateTime.Parse(row["OperatTime"].ToString()));
				}
				if (row["ColumnPath"] != null)
				{
					train_NewUsers.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["CertId"] != null)
				{
					train_NewUsers.CertId = row["CertId"].ToString();
				}
				if (row["ProjectId"] != null && row["ProjectId"].ToString() != "")
				{
					train_NewUsers.ProjectId = new Guid(row["ProjectId"].ToString());
				}
				if (row["CertIdPreFix"] != null)
				{
					train_NewUsers.CertIdPreFix = row["CertIdPreFix"].ToString();
				}
				if (row["CertIdPreFixNo"] != null && row["CertIdPreFixNo"].ToString() != "")
				{
					train_NewUsers.CertIdPreFixNo = new int?(int.Parse(row["CertIdPreFixNo"].ToString()));
				}
				if (row["IsChecked"] != null && row["IsChecked"].ToString() != "")
				{
					if (row["IsChecked"].ToString() == "1" || row["IsChecked"].ToString().ToLower() == "true")
					{
						train_NewUsers.IsChecked = true;
					}
					else
					{
						train_NewUsers.IsChecked = false;
					}
				}
				if (row["IsCheckedBy"] != null && row["IsCheckedBy"].ToString() != "")
				{
					train_NewUsers.IsCheckedBy = new Guid(row["IsCheckedBy"].ToString());
				}
				if (row["IsCheckedTime"] != null && row["IsCheckedTime"].ToString() != "")
				{
					train_NewUsers.IsCheckedTime = new DateTime?(DateTime.Parse(row["IsCheckedTime"].ToString()));
				}
				if (row["IsCountyPassed"] != null && row["IsCountyPassed"].ToString() != "")
				{
					if (row["IsCountyPassed"].ToString() == "1" || row["IsCountyPassed"].ToString().ToLower() == "true")
					{
						train_NewUsers.IsCountyPassed = true;
					}
					else
					{
						train_NewUsers.IsCountyPassed = false;
					}
				}
				if (row["IsCountyPassedTime"] != null && row["IsCountyPassedTime"].ToString() != "")
				{
					train_NewUsers.IsCountyPassedTime = new DateTime?(DateTime.Parse(row["IsCountyPassedTime"].ToString()));
				}
				if (row["IsCityPassed"] != null && row["IsCityPassed"].ToString() != "")
				{
					if (row["IsCityPassed"].ToString() == "1" || row["IsCityPassed"].ToString().ToLower() == "true")
					{
						train_NewUsers.IsCityPassed = true;
					}
					else
					{
						train_NewUsers.IsCityPassed = false;
					}
				}
				if (row["IsCityPassedTime"] != null && row["IsCityPassedTime"].ToString() != "")
				{
					train_NewUsers.IsCityPassedTime = new DateTime?(DateTime.Parse(row["IsCityPassedTime"].ToString()));
				}
				if (row["IsOK"] != null && row["IsOK"].ToString() != "")
				{
					if (row["IsOK"].ToString() == "1" || row["IsOK"].ToString().ToLower() == "true")
					{
						train_NewUsers.IsOK = true;
					}
					else
					{
						train_NewUsers.IsOK = false;
					}
				}
				if (row["IsOKTime"] != null && row["IsOKTime"].ToString() != "")
				{
					train_NewUsers.IsOKTime = new DateTime?(DateTime.Parse(row["IsOKTime"].ToString()));
				}
				if (row["TrainSubject"] != null)
				{
					train_NewUsers.TrainSubject = row["TrainSubject"].ToString();
				}
				if (row["XueDuan"] != null)
				{
					train_NewUsers.XueDuan = row["XueDuan"].ToString();
				}
				if (row["UserTypeId"] != null && row["UserTypeId"].ToString() != "")
				{
					train_NewUsers.UserTypeId = new int?(int.Parse(row["UserTypeId"].ToString()));
				}
				if (row["ModelId"] != null && row["ModelId"].ToString() != "")
				{
					train_NewUsers.ModelId = new int?(int.Parse(row["ModelId"].ToString()));
				}
			}
			return train_NewUsers;
		}

		// Token: 0x060000EB RID: 235 RVA: 0x000143B0 File Offset: 0x000133B0
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select TrainUserID,UserId,ColumnId,CreateDate,Achievement,IsOnline,IsPassed,PassedBy,PassTime,IsDeny,DenyReason,OperatTime,ColumnPath,CertId,ProjectId,CertIdPreFix,CertIdPreFixNo,IsChecked,IsCheckedBy,IsCheckedTime,IsCountyPassed,IsCountyPassedTime,IsCityPassed,IsCityPassedTime,IsOK,IsOKTime,TrainSubject,UserTypeId,XueDuan,ModelId ");
			stringBuilder.Append(" FROM Train_NewUsers ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060000EC RID: 236 RVA: 0x00014418 File Offset: 0x00013418
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" TrainUserID,UserId,ColumnId,CreateDate,Achievement,IsOnline,IsPassed,PassedBy,PassTime,IsDeny,DenyReason,OperatTime,ColumnPath,CertId,ProjectId,CertIdPreFix,CertIdPreFixNo,IsChecked,IsCheckedBy,IsCheckedTime,IsCountyPassed,IsCountyPassedTime,IsCityPassed,IsCityPassedTime,IsOK,IsOKTime,TrainSubject,UserTypeId,XueDuan,ModelId ");
			stringBuilder.Append(" FROM Train_NewUsers ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060000ED RID: 237 RVA: 0x000144C4 File Offset: 0x000134C4
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM Train_NewUsers ");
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

		// Token: 0x060000EE RID: 238 RVA: 0x00014538 File Offset: 0x00013538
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
				stringBuilder.Append("order by T.TrainUserID desc");
			}
			stringBuilder.Append(")AS Row, T.*  from Train_NewUsers T ");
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
