using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.DBUtility;
using YunEdu.Model;

namespace YunEdu.DAL
{
	// Token: 0x02000032 RID: 50
	public class Train_Users
	{
		// Token: 0x0600028A RID: 650 RVA: 0x00035520 File Offset: 0x00034520
		public bool Exists(Guid TrainUserID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@TrainUserID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = TrainUserID;
			int num2;
			int num = DbHelperSQL.RunProcedure("Train_Users_Exists", array, out num2, null);
			return num == 1;
		}

		// Token: 0x0600028B RID: 651 RVA: 0x00035584 File Offset: 0x00034584
		public void Add1(Train_Users model)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@TrainUserID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@IdCards", SqlDbType.VarChar, 200),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@CreateDate", SqlDbType.DateTime),
				new SqlParameter("@Achievement", SqlDbType.VarChar, 20),
				new SqlParameter("@IsOnline", SqlDbType.Bit, 1),
				new SqlParameter("@IsPassed", SqlDbType.Bit, 1),
				new SqlParameter("@PassedBy", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@PassTime", SqlDbType.DateTime),
				new SqlParameter("@IsDeny", SqlDbType.Bit, 1),
				new SqlParameter("@DenyReason", SqlDbType.NVarChar, 100),
				new SqlParameter("@ColumnPath", SqlDbType.VarChar, 500),
				new SqlParameter("@CertId", SqlDbType.VarChar, 30),
				new SqlParameter("@ProjectId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@OperatTime", SqlDbType.DateTime),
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
				new SqlParameter("@TrainSubject", SqlDbType.VarChar, 50),
				new SqlParameter("@UserTypeId", SqlDbType.Int, 4),
				new SqlParameter("@IsOKTime", SqlDbType.DateTime)
			};
			array[0].Value = model.TrainUserID;
			array[1].Value = model.UserId;
			array[2].Value = model.IdCards;
			array[3].Value = model.ColumnId;
			array[4].Value = model.CreateDate;
			array[5].Value = model.Achievement;
			array[6].Value = model.IsOnline;
			array[7].Value = model.IsPassed;
			array[8].Value = model.PassedBy;
			array[9].Value = model.PassTime;
			array[10].Value = model.IsDeny;
			array[11].Value = model.DenyReason;
			array[12].Value = model.ColumnPath;
			array[13].Value = model.CertId;
			array[14].Value = model.ProjectId;
			array[15].Value = model.OperatTime;
			array[16].Value = model.CertIdPreFix;
			array[17].Value = model.CertIdPreFixNo;
			array[18].Value = model.IsChecked;
			array[19].Value = model.IsCheckedBy;
			array[20].Value = model.IsCheckedTime;
			array[21].Value = model.IsCountyPassed;
			array[22].Value = model.IsCountyPassedTime;
			array[23].Value = model.IsCityPassed;
			array[24].Value = model.IsCityPassedTime;
			array[25].Value = model.IsOK;
			array[26].Value = model.TrainSubject;
			array[27].Value = model.UserTypeId;
			array[28].Value = model.IsOKTime;
			int num;
			DbHelperSQL.RunProcedure("Train_Users_ADD1", array, out num, null);
		}

		// Token: 0x0600028C RID: 652 RVA: 0x000359C0 File Offset: 0x000349C0
		public void Add(Train_Users model)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@TrainUserID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@IdCards", SqlDbType.VarChar, 200),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@CreateDate", SqlDbType.DateTime),
				new SqlParameter("@Achievement", SqlDbType.VarChar, 20),
				new SqlParameter("@IsOnline", SqlDbType.Bit, 1),
				new SqlParameter("@IsPassed", SqlDbType.Bit, 1),
				new SqlParameter("@PassedBy", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@PassTime", SqlDbType.DateTime),
				new SqlParameter("@IsDeny", SqlDbType.Bit, 1),
				new SqlParameter("@DenyReason", SqlDbType.NVarChar, 100),
				new SqlParameter("@ColumnPath", SqlDbType.VarChar, 500),
				new SqlParameter("@CertId", SqlDbType.VarChar, 30),
				new SqlParameter("@ProjectId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@OperatTime", SqlDbType.DateTime),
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
				new SqlParameter("@TrainSubject", SqlDbType.VarChar, 50),
				new SqlParameter("@UserTypeId", SqlDbType.Int, 4),
				new SqlParameter("@IsOKTime", SqlDbType.DateTime)
			};
			array[0].Value = model.TrainUserID;
			array[1].Value = model.UserId;
			array[2].Value = model.IdCards;
			array[3].Value = model.ColumnId;
			array[4].Value = model.CreateDate;
			array[5].Value = model.Achievement;
			array[6].Value = model.IsOnline;
			array[7].Value = model.IsPassed;
			array[8].Value = model.PassedBy;
			array[9].Value = model.PassTime;
			array[10].Value = model.IsDeny;
			array[11].Value = model.DenyReason;
			array[12].Value = model.ColumnPath;
			array[13].Value = model.CertId;
			array[14].Value = model.ProjectId;
			array[15].Value = model.OperatTime;
			array[16].Value = model.CertIdPreFix;
			array[17].Value = model.CertIdPreFixNo;
			array[18].Value = model.IsChecked;
			array[19].Value = model.IsCheckedBy;
			array[20].Value = model.IsCheckedTime;
			array[21].Value = model.IsCountyPassed;
			array[22].Value = model.IsCountyPassedTime;
			array[23].Value = model.IsCityPassed;
			array[24].Value = model.IsCityPassedTime;
			array[25].Value = model.IsOK;
			array[26].Value = model.TrainSubject;
			array[27].Value = model.UserTypeId;
			array[28].Value = model.IsOKTime;
			int num;
			DbHelperSQL.RunProcedure("Train_Users_ADD", array, out num, null);
		}

		// Token: 0x0600028D RID: 653 RVA: 0x00035DFC File Offset: 0x00034DFC
		public bool Update1(Train_Users model)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@TrainUserID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@IdCards", SqlDbType.VarChar, 200),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@CreateDate", SqlDbType.DateTime),
				new SqlParameter("@Achievement", SqlDbType.VarChar, 20),
				new SqlParameter("@IsOnline", SqlDbType.Bit, 1),
				new SqlParameter("@IsPassed", SqlDbType.Bit, 1),
				new SqlParameter("@PassedBy", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@PassTime", SqlDbType.DateTime),
				new SqlParameter("@IsDeny", SqlDbType.Bit, 1),
				new SqlParameter("@DenyReason", SqlDbType.NVarChar, 100),
				new SqlParameter("@ColumnPath", SqlDbType.VarChar, 500),
				new SqlParameter("@CertId", SqlDbType.VarChar, 30),
				new SqlParameter("@ProjectId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@OperatTime", SqlDbType.DateTime),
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
				new SqlParameter("@TrainSubject", SqlDbType.VarChar, 50),
				new SqlParameter("@UserTypeId", SqlDbType.Int, 4),
				new SqlParameter("@IsOKTime", SqlDbType.DateTime)
			};
			array[0].Value = model.TrainUserID;
			array[1].Value = model.UserId;
			array[2].Value = model.IdCards;
			array[3].Value = model.ColumnId;
			array[4].Value = model.CreateDate;
			array[5].Value = model.Achievement;
			array[6].Value = model.IsOnline;
			array[7].Value = model.IsPassed;
			array[8].Value = model.PassedBy;
			array[9].Value = model.PassTime;
			array[10].Value = model.IsDeny;
			array[11].Value = model.DenyReason;
			array[12].Value = model.ColumnPath;
			array[13].Value = model.CertId;
			array[14].Value = model.ProjectId;
			array[15].Value = model.OperatTime;
			array[16].Value = model.CertIdPreFix;
			array[17].Value = model.CertIdPreFixNo;
			array[18].Value = model.IsChecked;
			array[19].Value = model.IsCheckedBy;
			array[20].Value = model.IsCheckedTime;
			array[21].Value = model.IsCountyPassed;
			array[22].Value = model.IsCountyPassedTime;
			array[23].Value = model.IsCityPassed;
			array[24].Value = model.IsCityPassedTime;
			array[25].Value = model.IsOK;
			array[26].Value = model.TrainSubject;
			array[27].Value = model.UserTypeId;
			array[28].Value = model.IsOKTime;
			DbHelperSQL.RunProcedure("Train_Users_Update1", array, out num, null);
			return num > 0;
		}

		// Token: 0x0600028E RID: 654 RVA: 0x00036250 File Offset: 0x00035250
		public bool Update(Train_Users model)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@TrainUserID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@IdCards", SqlDbType.VarChar, 200),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@CreateDate", SqlDbType.DateTime),
				new SqlParameter("@Achievement", SqlDbType.VarChar, 20),
				new SqlParameter("@IsOnline", SqlDbType.Bit, 1),
				new SqlParameter("@IsPassed", SqlDbType.Bit, 1),
				new SqlParameter("@PassedBy", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@PassTime", SqlDbType.DateTime),
				new SqlParameter("@IsDeny", SqlDbType.Bit, 1),
				new SqlParameter("@DenyReason", SqlDbType.NVarChar, 100),
				new SqlParameter("@ColumnPath", SqlDbType.VarChar, 500),
				new SqlParameter("@CertId", SqlDbType.VarChar, 30),
				new SqlParameter("@ProjectId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@OperatTime", SqlDbType.DateTime),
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
				new SqlParameter("@TrainSubject", SqlDbType.VarChar, 50),
				new SqlParameter("@UserTypeId", SqlDbType.Int, 4),
				new SqlParameter("@IsOKTime", SqlDbType.DateTime)
			};
			array[0].Value = model.TrainUserID;
			array[1].Value = model.UserId;
			array[2].Value = model.IdCards;
			array[3].Value = model.ColumnId;
			array[4].Value = model.CreateDate;
			array[5].Value = model.Achievement;
			array[6].Value = model.IsOnline;
			array[7].Value = model.IsPassed;
			array[8].Value = model.PassedBy;
			array[9].Value = model.PassTime;
			array[10].Value = model.IsDeny;
			array[11].Value = model.DenyReason;
			array[12].Value = model.ColumnPath;
			array[13].Value = model.CertId;
			array[14].Value = model.ProjectId;
			array[15].Value = model.OperatTime;
			array[16].Value = model.CertIdPreFix;
			array[17].Value = model.CertIdPreFixNo;
			array[18].Value = model.IsChecked;
			array[19].Value = model.IsCheckedBy;
			array[20].Value = model.IsCheckedTime;
			array[21].Value = model.IsCountyPassed;
			array[22].Value = model.IsCountyPassedTime;
			array[23].Value = model.IsCityPassed;
			array[24].Value = model.IsCityPassedTime;
			array[25].Value = model.IsOK;
			array[26].Value = model.TrainSubject;
			array[27].Value = model.UserTypeId;
			array[28].Value = model.IsOKTime;
			DbHelperSQL.RunProcedure("Train_Users_Update", array, out num, 3600, null);
			return num > 0;
		}

		// Token: 0x0600028F RID: 655 RVA: 0x000366AC File Offset: 0x000356AC
		public bool Delete(Guid TrainUserID)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@TrainUserID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = TrainUserID;
			DbHelperSQL.RunProcedure("Train_Users_Delete", array, out num, null);
			return num > 0;
		}

		// Token: 0x06000290 RID: 656 RVA: 0x0003670C File Offset: 0x0003570C
		public bool DeleteList(string TrainUserIDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from Train_Users ");
			stringBuilder.Append(" where TrainUserID in (" + TrainUserIDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000291 RID: 657 RVA: 0x00036768 File Offset: 0x00035768
		public Train_Users GetModelByUserIdProjectId1(Guid UserID, Guid ProjectId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ProjectId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = UserID;
			array[1].Value = ProjectId;
			Train_Users train_Users = new Train_Users();
			DataSet dataSet = DbHelperSQL.RunProcedure("Train_Users_GetModelByUserIdProjectId1", array, "ds", null);
			Train_Users result;
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				if (dataSet.Tables[0].Rows[0]["TrainUserID"].ToString() != "")
				{
					train_Users.TrainUserID = new Guid(dataSet.Tables[0].Rows[0]["TrainUserID"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["UserId"].ToString() != "")
				{
					train_Users.UserId = new Guid(dataSet.Tables[0].Rows[0]["UserId"].ToString());
				}
				train_Users.IdCards = dataSet.Tables[0].Rows[0]["IdCards"].ToString();
				if (dataSet.Tables[0].Rows[0]["ColumnId"].ToString() != "")
				{
					train_Users.ColumnId = new int?(int.Parse(dataSet.Tables[0].Rows[0]["ColumnId"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["CreateDate"].ToString() != "")
				{
					train_Users.CreateDate = new DateTime?(DateTime.Parse(dataSet.Tables[0].Rows[0]["CreateDate"].ToString()));
				}
				train_Users.Achievement = dataSet.Tables[0].Rows[0]["Achievement"].ToString();
				if (dataSet.Tables[0].Rows[0]["IsOnline"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsOnline"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsOnline"].ToString().ToLower() == "true")
					{
						train_Users.IsOnline = new bool?(true);
					}
					else
					{
						train_Users.IsOnline = new bool?(false);
					}
				}
				if (dataSet.Tables[0].Rows[0]["IsPassed"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsPassed"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsPassed"].ToString().ToLower() == "true")
					{
						train_Users.IsPassed = new bool?(true);
					}
					else
					{
						train_Users.IsPassed = new bool?(false);
					}
				}
				if (dataSet.Tables[0].Rows[0]["PassedBy"].ToString() != "")
				{
					train_Users.PassedBy = new Guid(dataSet.Tables[0].Rows[0]["PassedBy"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["PassTime"].ToString() != "")
				{
					train_Users.PassTime = new DateTime?(DateTime.Parse(dataSet.Tables[0].Rows[0]["PassTime"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["IsDeny"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsDeny"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsDeny"].ToString().ToLower() == "true")
					{
						train_Users.IsDeny = new bool?(true);
					}
					else
					{
						train_Users.IsDeny = new bool?(false);
					}
				}
				train_Users.DenyReason = dataSet.Tables[0].Rows[0]["DenyReason"].ToString();
				train_Users.ColumnPath = dataSet.Tables[0].Rows[0]["ColumnPath"].ToString();
				if (dataSet.Tables[0].Rows[0]["OperatTime"].ToString() != "")
				{
					train_Users.OperatTime = new DateTime?(DateTime.Parse(dataSet.Tables[0].Rows[0]["OperatTime"].ToString()));
				}
				train_Users.CertId = dataSet.Tables[0].Rows[0]["CertId"].ToString();
				if (dataSet.Tables[0].Rows[0]["ProjectId"].ToString() != "")
				{
					train_Users.ProjectId = new Guid(dataSet.Tables[0].Rows[0]["ProjectId"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["CertIdPreFix"] != null && dataSet.Tables[0].Rows[0]["CertIdPreFix"].ToString() != "")
				{
					train_Users.CertIdPreFix = dataSet.Tables[0].Rows[0]["CertIdPreFix"].ToString();
				}
				if (dataSet.Tables[0].Rows[0]["CertIdPreFixNo"] != null && dataSet.Tables[0].Rows[0]["CertIdPreFixNo"].ToString() != "")
				{
					train_Users.CertIdPreFixNo = new int?(int.Parse(dataSet.Tables[0].Rows[0]["CertIdPreFixNo"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["IsChecked"] != null && dataSet.Tables[0].Rows[0]["IsChecked"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsChecked"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsChecked"].ToString().ToLower() == "true")
					{
						train_Users.IsChecked = new bool?(true);
					}
					else
					{
						train_Users.IsChecked = new bool?(false);
					}
				}
				if (dataSet.Tables[0].Rows[0]["IsCheckedBy"] != null && dataSet.Tables[0].Rows[0]["IsCheckedBy"].ToString() != "")
				{
					train_Users.IsCheckedBy = new Guid(dataSet.Tables[0].Rows[0]["IsCheckedBy"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["IsCheckedTime"] != null && dataSet.Tables[0].Rows[0]["IsCheckedTime"].ToString() != "")
				{
					train_Users.IsCheckedTime = new DateTime?(DateTime.Parse(dataSet.Tables[0].Rows[0]["IsCheckedTime"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["IsCountyPassed"] != null && dataSet.Tables[0].Rows[0]["IsCountyPassed"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsCountyPassed"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsCountyPassed"].ToString().ToLower() == "true")
					{
						train_Users.IsCountyPassed = new bool?(true);
					}
					else
					{
						train_Users.IsCountyPassed = new bool?(false);
					}
				}
				if (dataSet.Tables[0].Rows[0]["IsCountyPassedTime"] != null && dataSet.Tables[0].Rows[0]["IsCountyPassedTime"].ToString() != "")
				{
					train_Users.IsCountyPassedTime = new DateTime?(DateTime.Parse(dataSet.Tables[0].Rows[0]["IsCountyPassedTime"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["IsCityPassed"] != null && dataSet.Tables[0].Rows[0]["IsCityPassed"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsCityPassed"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsCityPassed"].ToString().ToLower() == "true")
					{
						train_Users.IsCityPassed = new bool?(true);
					}
					else
					{
						train_Users.IsCityPassed = new bool?(false);
					}
				}
				if (dataSet.Tables[0].Rows[0]["IsCityPassedTime"] != null && dataSet.Tables[0].Rows[0]["IsCityPassedTime"].ToString() != "")
				{
					train_Users.IsCityPassedTime = new DateTime?(DateTime.Parse(dataSet.Tables[0].Rows[0]["IsCityPassedTime"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["IsOK"] != null && dataSet.Tables[0].Rows[0]["IsOK"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsOK"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsOK"].ToString().ToLower() == "true")
					{
						train_Users.IsOK = new bool?(true);
					}
					else
					{
						train_Users.IsOK = new bool?(false);
					}
				}
				if (dataSet.Tables[0].Rows[0]["IsOKTime"] != null && dataSet.Tables[0].Rows[0]["IsOKTime"].ToString() != "")
				{
					train_Users.IsOKTime = new DateTime?(DateTime.Parse(dataSet.Tables[0].Rows[0]["IsOKTime"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["UserTypeId"] != null && dataSet.Tables[0].Rows[0]["UserTypeId"].ToString() != "")
				{
					train_Users.UserTypeId = int.Parse(dataSet.Tables[0].Rows[0]["UserTypeId"].ToString());
				}
				train_Users.TrainSubject = dataSet.Tables[0].Rows[0]["TrainSubject"].ToString();
				result = train_Users;
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06000292 RID: 658 RVA: 0x000377A4 File Offset: 0x000367A4
		public Train_Users GetModelByUserIdProjectId(Guid UserID, Guid ProjectId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ProjectId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = UserID;
			array[1].Value = ProjectId;
			Train_Users train_Users = new Train_Users();
			DataSet dataSet = DbHelperSQL.RunProcedure("Train_Users_GetModelByUserIdProjectId", array, "ds", null);
			Train_Users result;
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				if (dataSet.Tables[0].Rows[0]["TrainUserID"].ToString() != "")
				{
					train_Users.TrainUserID = new Guid(dataSet.Tables[0].Rows[0]["TrainUserID"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["UserId"].ToString() != "")
				{
					train_Users.UserId = new Guid(dataSet.Tables[0].Rows[0]["UserId"].ToString());
				}
				train_Users.IdCards = dataSet.Tables[0].Rows[0]["IdCards"].ToString();
				if (dataSet.Tables[0].Rows[0]["ColumnId"].ToString() != "")
				{
					train_Users.ColumnId = new int?(int.Parse(dataSet.Tables[0].Rows[0]["ColumnId"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["CreateDate"].ToString() != "")
				{
					train_Users.CreateDate = new DateTime?(DateTime.Parse(dataSet.Tables[0].Rows[0]["CreateDate"].ToString()));
				}
				train_Users.Achievement = dataSet.Tables[0].Rows[0]["Achievement"].ToString();
				if (dataSet.Tables[0].Rows[0]["IsOnline"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsOnline"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsOnline"].ToString().ToLower() == "true")
					{
						train_Users.IsOnline = new bool?(true);
					}
					else
					{
						train_Users.IsOnline = new bool?(false);
					}
				}
				if (dataSet.Tables[0].Rows[0]["IsPassed"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsPassed"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsPassed"].ToString().ToLower() == "true")
					{
						train_Users.IsPassed = new bool?(true);
					}
					else
					{
						train_Users.IsPassed = new bool?(false);
					}
				}
				if (dataSet.Tables[0].Rows[0]["PassedBy"].ToString() != "")
				{
					train_Users.PassedBy = new Guid(dataSet.Tables[0].Rows[0]["PassedBy"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["PassTime"].ToString() != "")
				{
					train_Users.PassTime = new DateTime?(DateTime.Parse(dataSet.Tables[0].Rows[0]["PassTime"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["IsDeny"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsDeny"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsDeny"].ToString().ToLower() == "true")
					{
						train_Users.IsDeny = new bool?(true);
					}
					else
					{
						train_Users.IsDeny = new bool?(false);
					}
				}
				train_Users.DenyReason = dataSet.Tables[0].Rows[0]["DenyReason"].ToString();
				train_Users.ColumnPath = dataSet.Tables[0].Rows[0]["ColumnPath"].ToString();
				if (dataSet.Tables[0].Rows[0]["OperatTime"].ToString() != "")
				{
					train_Users.OperatTime = new DateTime?(DateTime.Parse(dataSet.Tables[0].Rows[0]["OperatTime"].ToString()));
				}
				train_Users.CertId = dataSet.Tables[0].Rows[0]["CertId"].ToString();
				if (dataSet.Tables[0].Rows[0]["ProjectId"].ToString() != "")
				{
					train_Users.ProjectId = new Guid(dataSet.Tables[0].Rows[0]["ProjectId"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["CertIdPreFix"] != null && dataSet.Tables[0].Rows[0]["CertIdPreFix"].ToString() != "")
				{
					train_Users.CertIdPreFix = dataSet.Tables[0].Rows[0]["CertIdPreFix"].ToString();
				}
				if (dataSet.Tables[0].Rows[0]["CertIdPreFixNo"] != null && dataSet.Tables[0].Rows[0]["CertIdPreFixNo"].ToString() != "")
				{
					train_Users.CertIdPreFixNo = new int?(int.Parse(dataSet.Tables[0].Rows[0]["CertIdPreFixNo"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["IsChecked"] != null && dataSet.Tables[0].Rows[0]["IsChecked"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsChecked"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsChecked"].ToString().ToLower() == "true")
					{
						train_Users.IsChecked = new bool?(true);
					}
					else
					{
						train_Users.IsChecked = new bool?(false);
					}
				}
				if (dataSet.Tables[0].Rows[0]["IsCheckedBy"] != null && dataSet.Tables[0].Rows[0]["IsCheckedBy"].ToString() != "")
				{
					train_Users.IsCheckedBy = new Guid(dataSet.Tables[0].Rows[0]["IsCheckedBy"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["IsCheckedTime"] != null && dataSet.Tables[0].Rows[0]["IsCheckedTime"].ToString() != "")
				{
					train_Users.IsCheckedTime = new DateTime?(DateTime.Parse(dataSet.Tables[0].Rows[0]["IsCheckedTime"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["IsCountyPassed"] != null && dataSet.Tables[0].Rows[0]["IsCountyPassed"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsCountyPassed"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsCountyPassed"].ToString().ToLower() == "true")
					{
						train_Users.IsCountyPassed = new bool?(true);
					}
					else
					{
						train_Users.IsCountyPassed = new bool?(false);
					}
				}
				if (dataSet.Tables[0].Rows[0]["IsCountyPassedTime"] != null && dataSet.Tables[0].Rows[0]["IsCountyPassedTime"].ToString() != "")
				{
					train_Users.IsCountyPassedTime = new DateTime?(DateTime.Parse(dataSet.Tables[0].Rows[0]["IsCountyPassedTime"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["IsCityPassed"] != null && dataSet.Tables[0].Rows[0]["IsCityPassed"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsCityPassed"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsCityPassed"].ToString().ToLower() == "true")
					{
						train_Users.IsCityPassed = new bool?(true);
					}
					else
					{
						train_Users.IsCityPassed = new bool?(false);
					}
				}
				if (dataSet.Tables[0].Rows[0]["IsCityPassedTime"] != null && dataSet.Tables[0].Rows[0]["IsCityPassedTime"].ToString() != "")
				{
					train_Users.IsCityPassedTime = new DateTime?(DateTime.Parse(dataSet.Tables[0].Rows[0]["IsCityPassedTime"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["IsOK"] != null && dataSet.Tables[0].Rows[0]["IsOK"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsOK"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsOK"].ToString().ToLower() == "true")
					{
						train_Users.IsOK = new bool?(true);
					}
					else
					{
						train_Users.IsOK = new bool?(false);
					}
				}
				if (dataSet.Tables[0].Rows[0]["IsOKTime"] != null && dataSet.Tables[0].Rows[0]["IsOKTime"].ToString() != "")
				{
					train_Users.IsOKTime = new DateTime?(DateTime.Parse(dataSet.Tables[0].Rows[0]["IsOKTime"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["UserTypeId"] != null && dataSet.Tables[0].Rows[0]["UserTypeId"].ToString() != "")
				{
					train_Users.UserTypeId = int.Parse(dataSet.Tables[0].Rows[0]["UserTypeId"].ToString());
				}
				train_Users.TrainSubject = dataSet.Tables[0].Rows[0]["TrainSubject"].ToString();
				result = train_Users;
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06000293 RID: 659 RVA: 0x000387E0 File Offset: 0x000377E0
		public Train_Users GetModelByUserIdColumnId(Guid UserID, int ColumnId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnID", SqlDbType.Int, 4)
			};
			array[0].Value = UserID;
			array[1].Value = ColumnId;
			Train_Users train_Users = new Train_Users();
			DataSet dataSet = DbHelperSQL.RunProcedure("Train_Users_GetModelByUserIdColumnId", array, "ds", null);
			Train_Users result;
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				if (dataSet.Tables[0].Rows[0]["TrainUserID"].ToString() != "")
				{
					train_Users.TrainUserID = new Guid(dataSet.Tables[0].Rows[0]["TrainUserID"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["UserId"].ToString() != "")
				{
					train_Users.UserId = new Guid(dataSet.Tables[0].Rows[0]["UserId"].ToString());
				}
				train_Users.IdCards = dataSet.Tables[0].Rows[0]["IdCards"].ToString();
				if (dataSet.Tables[0].Rows[0]["ColumnId"].ToString() != "")
				{
					train_Users.ColumnId = new int?(int.Parse(dataSet.Tables[0].Rows[0]["ColumnId"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["CreateDate"].ToString() != "")
				{
					train_Users.CreateDate = new DateTime?(DateTime.Parse(dataSet.Tables[0].Rows[0]["CreateDate"].ToString()));
				}
				train_Users.Achievement = dataSet.Tables[0].Rows[0]["Achievement"].ToString();
				if (dataSet.Tables[0].Rows[0]["IsOnline"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsOnline"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsOnline"].ToString().ToLower() == "true")
					{
						train_Users.IsOnline = new bool?(true);
					}
					else
					{
						train_Users.IsOnline = new bool?(false);
					}
				}
				if (dataSet.Tables[0].Rows[0]["IsPassed"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsPassed"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsPassed"].ToString().ToLower() == "true")
					{
						train_Users.IsPassed = new bool?(true);
					}
					else
					{
						train_Users.IsPassed = new bool?(false);
					}
				}
				if (dataSet.Tables[0].Rows[0]["PassedBy"].ToString() != "")
				{
					train_Users.PassedBy = new Guid(dataSet.Tables[0].Rows[0]["PassedBy"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["PassTime"].ToString() != "")
				{
					train_Users.PassTime = new DateTime?(DateTime.Parse(dataSet.Tables[0].Rows[0]["PassTime"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["IsDeny"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsDeny"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsDeny"].ToString().ToLower() == "true")
					{
						train_Users.IsDeny = new bool?(true);
					}
					else
					{
						train_Users.IsDeny = new bool?(false);
					}
				}
				train_Users.DenyReason = dataSet.Tables[0].Rows[0]["DenyReason"].ToString();
				train_Users.ColumnPath = dataSet.Tables[0].Rows[0]["ColumnPath"].ToString();
				if (dataSet.Tables[0].Rows[0]["OperatTime"].ToString() != "")
				{
					train_Users.OperatTime = new DateTime?(DateTime.Parse(dataSet.Tables[0].Rows[0]["OperatTime"].ToString()));
				}
				train_Users.CertId = dataSet.Tables[0].Rows[0]["CertId"].ToString();
				if (dataSet.Tables[0].Rows[0]["ProjectId"].ToString() != "")
				{
					train_Users.ProjectId = new Guid(dataSet.Tables[0].Rows[0]["ProjectId"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["CertIdPreFix"] != null && dataSet.Tables[0].Rows[0]["CertIdPreFix"].ToString() != "")
				{
					train_Users.CertIdPreFix = dataSet.Tables[0].Rows[0]["CertIdPreFix"].ToString();
				}
				if (dataSet.Tables[0].Rows[0]["CertIdPreFixNo"] != null && dataSet.Tables[0].Rows[0]["CertIdPreFixNo"].ToString() != "")
				{
					train_Users.CertIdPreFixNo = new int?(int.Parse(dataSet.Tables[0].Rows[0]["CertIdPreFixNo"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["IsChecked"] != null && dataSet.Tables[0].Rows[0]["IsChecked"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsChecked"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsChecked"].ToString().ToLower() == "true")
					{
						train_Users.IsChecked = new bool?(true);
					}
					else
					{
						train_Users.IsChecked = new bool?(false);
					}
				}
				if (dataSet.Tables[0].Rows[0]["IsCheckedBy"] != null && dataSet.Tables[0].Rows[0]["IsCheckedBy"].ToString() != "")
				{
					train_Users.IsCheckedBy = new Guid(dataSet.Tables[0].Rows[0]["IsCheckedBy"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["IsCheckedTime"] != null && dataSet.Tables[0].Rows[0]["IsCheckedTime"].ToString() != "")
				{
					train_Users.IsCheckedTime = new DateTime?(DateTime.Parse(dataSet.Tables[0].Rows[0]["IsCheckedTime"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["IsCountyPassed"] != null && dataSet.Tables[0].Rows[0]["IsCountyPassed"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsCountyPassed"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsCountyPassed"].ToString().ToLower() == "true")
					{
						train_Users.IsCountyPassed = new bool?(true);
					}
					else
					{
						train_Users.IsCountyPassed = new bool?(false);
					}
				}
				if (dataSet.Tables[0].Rows[0]["IsCountyPassedTime"] != null && dataSet.Tables[0].Rows[0]["IsCountyPassedTime"].ToString() != "")
				{
					train_Users.IsCountyPassedTime = new DateTime?(DateTime.Parse(dataSet.Tables[0].Rows[0]["IsCountyPassedTime"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["IsCityPassed"] != null && dataSet.Tables[0].Rows[0]["IsCityPassed"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsCityPassed"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsCityPassed"].ToString().ToLower() == "true")
					{
						train_Users.IsCityPassed = new bool?(true);
					}
					else
					{
						train_Users.IsCityPassed = new bool?(false);
					}
				}
				if (dataSet.Tables[0].Rows[0]["IsCityPassedTime"] != null && dataSet.Tables[0].Rows[0]["IsCityPassedTime"].ToString() != "")
				{
					train_Users.IsCityPassedTime = new DateTime?(DateTime.Parse(dataSet.Tables[0].Rows[0]["IsCityPassedTime"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["IsOK"] != null && dataSet.Tables[0].Rows[0]["IsOK"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsOK"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsOK"].ToString().ToLower() == "true")
					{
						train_Users.IsOK = new bool?(true);
					}
					else
					{
						train_Users.IsOK = new bool?(false);
					}
				}
				if (dataSet.Tables[0].Rows[0]["IsOKTime"] != null && dataSet.Tables[0].Rows[0]["IsOKTime"].ToString() != "")
				{
					train_Users.IsOKTime = new DateTime?(DateTime.Parse(dataSet.Tables[0].Rows[0]["IsOKTime"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["UserTypeId"] != null && dataSet.Tables[0].Rows[0]["UserTypeId"].ToString() != "")
				{
					train_Users.UserTypeId = int.Parse(dataSet.Tables[0].Rows[0]["UserTypeId"].ToString());
				}
				train_Users.TrainSubject = dataSet.Tables[0].Rows[0]["TrainSubject"].ToString();
				result = train_Users;
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06000294 RID: 660 RVA: 0x0003981C File Offset: 0x0003881C
		public Train_Users GetModel(Guid TrainUserID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@TrainUserID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = TrainUserID;
			Train_Users train_Users = new Train_Users();
			DataSet dataSet = DbHelperSQL.RunProcedure("Train_Users_GetModel", array, "ds", null);
			Train_Users result;
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				if (dataSet.Tables[0].Rows[0]["TrainUserID"].ToString() != "")
				{
					train_Users.TrainUserID = new Guid(dataSet.Tables[0].Rows[0]["TrainUserID"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["UserId"].ToString() != "")
				{
					train_Users.UserId = new Guid(dataSet.Tables[0].Rows[0]["UserId"].ToString());
				}
				train_Users.IdCards = dataSet.Tables[0].Rows[0]["IdCards"].ToString();
				if (dataSet.Tables[0].Rows[0]["ColumnId"].ToString() != "")
				{
					train_Users.ColumnId = new int?(int.Parse(dataSet.Tables[0].Rows[0]["ColumnId"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["CreateDate"].ToString() != "")
				{
					train_Users.CreateDate = new DateTime?(DateTime.Parse(dataSet.Tables[0].Rows[0]["CreateDate"].ToString()));
				}
				train_Users.Achievement = dataSet.Tables[0].Rows[0]["Achievement"].ToString();
				if (dataSet.Tables[0].Rows[0]["IsOnline"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsOnline"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsOnline"].ToString().ToLower() == "true")
					{
						train_Users.IsOnline = new bool?(true);
					}
					else
					{
						train_Users.IsOnline = new bool?(false);
					}
				}
				if (dataSet.Tables[0].Rows[0]["IsPassed"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsPassed"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsPassed"].ToString().ToLower() == "true")
					{
						train_Users.IsPassed = new bool?(true);
					}
					else
					{
						train_Users.IsPassed = new bool?(false);
					}
				}
				if (dataSet.Tables[0].Rows[0]["PassedBy"].ToString() != "")
				{
					train_Users.PassedBy = new Guid(dataSet.Tables[0].Rows[0]["PassedBy"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["PassTime"].ToString() != "")
				{
					train_Users.PassTime = new DateTime?(DateTime.Parse(dataSet.Tables[0].Rows[0]["PassTime"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["IsDeny"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsDeny"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsDeny"].ToString().ToLower() == "true")
					{
						train_Users.IsDeny = new bool?(true);
					}
					else
					{
						train_Users.IsDeny = new bool?(false);
					}
				}
				train_Users.DenyReason = dataSet.Tables[0].Rows[0]["DenyReason"].ToString();
				train_Users.ColumnPath = dataSet.Tables[0].Rows[0]["ColumnPath"].ToString();
				if (dataSet.Tables[0].Rows[0]["OperatTime"].ToString() != "")
				{
					train_Users.OperatTime = new DateTime?(DateTime.Parse(dataSet.Tables[0].Rows[0]["OperatTime"].ToString()));
				}
				train_Users.CertId = dataSet.Tables[0].Rows[0]["CertId"].ToString();
				if (dataSet.Tables[0].Rows[0]["ProjectId"].ToString() != "")
				{
					train_Users.ProjectId = new Guid(dataSet.Tables[0].Rows[0]["ProjectId"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["CertIdPreFix"] != null && dataSet.Tables[0].Rows[0]["CertIdPreFix"].ToString() != "")
				{
					train_Users.CertIdPreFix = dataSet.Tables[0].Rows[0]["CertIdPreFix"].ToString();
				}
				if (dataSet.Tables[0].Rows[0]["CertIdPreFixNo"] != null && dataSet.Tables[0].Rows[0]["CertIdPreFixNo"].ToString() != "")
				{
					train_Users.CertIdPreFixNo = new int?(int.Parse(dataSet.Tables[0].Rows[0]["CertIdPreFixNo"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["IsChecked"] != null && dataSet.Tables[0].Rows[0]["IsChecked"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsChecked"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsChecked"].ToString().ToLower() == "true")
					{
						train_Users.IsChecked = new bool?(true);
					}
					else
					{
						train_Users.IsChecked = new bool?(false);
					}
				}
				if (dataSet.Tables[0].Rows[0]["IsCheckedBy"] != null && dataSet.Tables[0].Rows[0]["IsCheckedBy"].ToString() != "")
				{
					train_Users.IsCheckedBy = new Guid(dataSet.Tables[0].Rows[0]["IsCheckedBy"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["IsCheckedTime"] != null && dataSet.Tables[0].Rows[0]["IsCheckedTime"].ToString() != "")
				{
					train_Users.IsCheckedTime = new DateTime?(DateTime.Parse(dataSet.Tables[0].Rows[0]["IsCheckedTime"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["IsCountyPassed"] != null && dataSet.Tables[0].Rows[0]["IsCountyPassed"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsCountyPassed"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsCountyPassed"].ToString().ToLower() == "true")
					{
						train_Users.IsCountyPassed = new bool?(true);
					}
					else
					{
						train_Users.IsCountyPassed = new bool?(false);
					}
				}
				if (dataSet.Tables[0].Rows[0]["IsCountyPassedTime"] != null && dataSet.Tables[0].Rows[0]["IsCountyPassedTime"].ToString() != "")
				{
					train_Users.IsCountyPassedTime = new DateTime?(DateTime.Parse(dataSet.Tables[0].Rows[0]["IsCountyPassedTime"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["IsCityPassed"] != null && dataSet.Tables[0].Rows[0]["IsCityPassed"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsCityPassed"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsCityPassed"].ToString().ToLower() == "true")
					{
						train_Users.IsCityPassed = new bool?(true);
					}
					else
					{
						train_Users.IsCityPassed = new bool?(false);
					}
				}
				if (dataSet.Tables[0].Rows[0]["IsCityPassedTime"] != null && dataSet.Tables[0].Rows[0]["IsCityPassedTime"].ToString() != "")
				{
					train_Users.IsCityPassedTime = new DateTime?(DateTime.Parse(dataSet.Tables[0].Rows[0]["IsCityPassedTime"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["IsOK"] != null && dataSet.Tables[0].Rows[0]["IsOK"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsOK"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsOK"].ToString().ToLower() == "true")
					{
						train_Users.IsOK = new bool?(true);
					}
					else
					{
						train_Users.IsOK = new bool?(false);
					}
				}
				if (dataSet.Tables[0].Rows[0]["IsOKTime"] != null && dataSet.Tables[0].Rows[0]["IsOKTime"].ToString() != "")
				{
					train_Users.IsOKTime = new DateTime?(DateTime.Parse(dataSet.Tables[0].Rows[0]["IsOKTime"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["UserTypeId"] != null && dataSet.Tables[0].Rows[0]["UserTypeId"].ToString() != "")
				{
					train_Users.UserTypeId = int.Parse(dataSet.Tables[0].Rows[0]["UserTypeId"].ToString());
				}
				train_Users.TrainSubject = dataSet.Tables[0].Rows[0]["TrainSubject"].ToString();
				result = train_Users;
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06000295 RID: 661 RVA: 0x0003A838 File Offset: 0x00039838
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM vw_Train_UserInfoDetails ");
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

		// Token: 0x06000296 RID: 662 RVA: 0x0003A8AC File Offset: 0x000398AC
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select * ");
			stringBuilder.Append(" FROM vw_Train_UserInfoDetails ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000297 RID: 663 RVA: 0x0003A914 File Offset: 0x00039914
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" * ");
			stringBuilder.Append(" FROM vw_Train_UserInfoDetails ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}
	}
}
