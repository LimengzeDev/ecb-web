using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.DBUtility;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.SQLServerDAL
{
	// Token: 0x02000014 RID: 20
	public class JC_FamilyInfos : IJC_FamilyInfos
	{
		// Token: 0x0600010B RID: 267 RVA: 0x00011958 File Offset: 0x0000FB58
		public bool Exists(Guid ID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			int num2;
			int num = DbHelperSQL.RunProcedure("UP_JC_FamilyInfos_Exists", array, out num2, null);
			return num == 1;
		}

		// Token: 0x0600010C RID: 268 RVA: 0x000119BC File Offset: 0x0000FBBC
		public bool Add(JC_FamilyInfos model)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@StudentCode", SqlDbType.NVarChar, 30),
				new SqlParameter("@Name", SqlDbType.NVarChar, 10),
				new SqlParameter("@ColumnID", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@RelationInfo", SqlDbType.NVarChar, 50),
				new SqlParameter("@NationCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@WorkUnit", SqlDbType.NVarChar, 100),
				new SqlParameter("@CurrentAddress", SqlDbType.NVarChar, 255),
				new SqlParameter("@RegisterPlace", SqlDbType.NVarChar, 100),
				new SqlParameter("@TelPhone", SqlDbType.NVarChar, 50),
				new SqlParameter("@IsGuardian", SqlDbType.Bit, 1),
				new SqlParameter("@CardTypeCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@IdCardNo", SqlDbType.NVarChar, 30),
				new SqlParameter("@Duty", SqlDbType.NVarChar, 50),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserName", SqlDbType.NVarChar, 50)
			};
			array[0].Value = model.ID;
			array[1].Value = model.StudentCode;
			array[2].Value = model.Name;
			array[3].Value = model.ColumnID;
			array[4].Value = model.ColumnPath;
			array[5].Value = model.RelationInfo;
			array[6].Value = model.NationCode;
			array[7].Value = model.WorkUnit;
			array[8].Value = model.CurrentAddress;
			array[9].Value = model.RegisterPlace;
			array[10].Value = model.TelPhone;
			array[11].Value = model.IsGuardian;
			array[12].Value = model.CardTypeCode;
			array[13].Value = model.IdCardNo;
			array[14].Value = model.Duty;
			if (model.UserId == Guid.Empty)
			{
				array[15].Value = DBNull.Value;
			}
			else
			{
				array[15].Value = model.UserId;
			}
			array[16].Value = model.UserName;
			int num;
			DbHelperSQL.RunProcedure("UP_JC_FamilyInfos_ADD", array, out num, null);
			return num > 0;
		}

		// Token: 0x0600010D RID: 269 RVA: 0x00011C6C File Offset: 0x0000FE6C
		public bool Update(JC_FamilyInfos model)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@StudentCode", SqlDbType.NVarChar, 30),
				new SqlParameter("@Name", SqlDbType.NVarChar, 10),
				new SqlParameter("@ColumnID", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@RelationInfo", SqlDbType.NVarChar, 50),
				new SqlParameter("@NationCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@WorkUnit", SqlDbType.NVarChar, 100),
				new SqlParameter("@CurrentAddress", SqlDbType.NVarChar, 255),
				new SqlParameter("@RegisterPlace", SqlDbType.NVarChar, 100),
				new SqlParameter("@TelPhone", SqlDbType.NVarChar, 50),
				new SqlParameter("@IsGuardian", SqlDbType.Bit, 1),
				new SqlParameter("@CardTypeCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@IdCardNo", SqlDbType.NVarChar, 30),
				new SqlParameter("@Duty", SqlDbType.NVarChar, 50),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserName", SqlDbType.NVarChar, 50)
			};
			array[0].Value = model.ID;
			array[1].Value = model.StudentCode;
			array[2].Value = model.Name;
			array[3].Value = model.ColumnID;
			array[4].Value = model.ColumnPath;
			array[5].Value = model.RelationInfo;
			array[6].Value = model.NationCode;
			array[7].Value = model.WorkUnit;
			array[8].Value = model.CurrentAddress;
			array[9].Value = model.RegisterPlace;
			array[10].Value = model.TelPhone;
			array[11].Value = model.IsGuardian;
			array[12].Value = model.CardTypeCode;
			array[13].Value = model.IdCardNo;
			array[14].Value = model.Duty;
			if (model.UserId == Guid.Empty)
			{
				array[15].Value = DBNull.Value;
			}
			else
			{
				array[15].Value = model.UserId;
			}
			array[16].Value = model.UserName;
			DbHelperSQL.RunProcedure("UP_JC_FamilyInfos_Update", array, out num, null);
			return num > 0;
		}

		// Token: 0x0600010E RID: 270 RVA: 0x00011F20 File Offset: 0x00010120
		public bool Delete(Guid ID)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			DbHelperSQL.RunProcedure("UP_JC_FamilyInfos_Delete", array, out num, null);
			return num > 0;
		}

		// Token: 0x0600010F RID: 271 RVA: 0x00011F80 File Offset: 0x00010180
		public bool DeleteList(string IDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from JC_FamilyInfos ");
			stringBuilder.Append(" where ID in (" + IDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000110 RID: 272 RVA: 0x00011FDC File Offset: 0x000101DC
		public JC_FamilyInfos GetModel(Guid ID)
		{
			DataSet list = this.GetList(string.Format(" ID='{0}' ", ID));
			JC_FamilyInfos result;
			if (list.Tables[0].Rows.Count > 0)
			{
				result = this.DataRowToModel(list.Tables[0].Rows[0]);
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06000111 RID: 273 RVA: 0x00012048 File Offset: 0x00010248
		public JC_FamilyInfos DataRowToModel(DataRow row)
		{
			JC_FamilyInfos jc_FamilyInfos = new JC_FamilyInfos();
			if (row != null)
			{
				if (row["ID"] != null && row["ID"].ToString() != "")
				{
					jc_FamilyInfos.ID = new Guid(row["ID"].ToString());
				}
				if (row["StudentCode"] != null)
				{
					jc_FamilyInfos.StudentCode = row["StudentCode"].ToString();
				}
				if (row["Name"] != null)
				{
					jc_FamilyInfos.Name = row["Name"].ToString();
				}
				if (row["ColumnID"] != null && row["ColumnID"].ToString() != "")
				{
					jc_FamilyInfos.ColumnID = new int?(int.Parse(row["ColumnID"].ToString()));
				}
				if (row["ColumnPath"] != null)
				{
					jc_FamilyInfos.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["RelationCode"] != null)
				{
					jc_FamilyInfos.RelationCode = row["RelationCode"].ToString();
				}
				if (row["RelationInfo"] != null)
				{
					jc_FamilyInfos.RelationInfo = row["RelationInfo"].ToString();
				}
				if (row["NationCode"] != null)
				{
					jc_FamilyInfos.NationCode = row["NationCode"].ToString();
				}
				if (row["WorkUnit"] != null)
				{
					jc_FamilyInfos.WorkUnit = row["WorkUnit"].ToString();
				}
				if (row["CurrentAddress"] != null)
				{
					jc_FamilyInfos.CurrentAddress = row["CurrentAddress"].ToString();
				}
				if (row["RegisterPlace"] != null)
				{
					jc_FamilyInfos.RegisterPlace = row["RegisterPlace"].ToString();
				}
				if (row["TelPhone"] != null)
				{
					jc_FamilyInfos.TelPhone = row["TelPhone"].ToString();
				}
				if (row["IsGuardian"] != null && row["IsGuardian"].ToString() != "")
				{
					if (row["IsGuardian"].ToString() == "1" || row["IsGuardian"].ToString().ToLower() == "true")
					{
						jc_FamilyInfos.IsGuardian = true;
					}
					else
					{
						jc_FamilyInfos.IsGuardian = false;
					}
				}
				if (row["CardTypeCode"] != null)
				{
					jc_FamilyInfos.CardTypeCode = row["CardTypeCode"].ToString();
				}
				if (row["IdCardNo"] != null)
				{
					jc_FamilyInfos.IdCardNo = row["IdCardNo"].ToString();
				}
				if (row["Duty"] != null)
				{
					jc_FamilyInfos.Duty = row["Duty"].ToString();
				}
				if (row["UserId"] != null && row["UserId"].ToString() != "")
				{
					jc_FamilyInfos.UserId = new Guid(row["UserId"].ToString());
				}
				if (row["UserName"] != null)
				{
					jc_FamilyInfos.UserName = row["UserName"].ToString();
				}
			}
			return jc_FamilyInfos;
		}

		// Token: 0x06000112 RID: 274 RVA: 0x00012450 File Offset: 0x00010650
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select b.*,[ID],[StudentCode],[Name],[ColumnID],[ColumnPath],[RelationInfo],[NationCode],[WorkUnit],[CurrentAddress],[RegisterPlace],[TelPhone],[IsGuardian],[CardTypeCode],[IdCardNo],[Duty],[UserId],[UserName]  ");
			stringBuilder.Append(" FROM JC_FamilyInfos a left join JC_StudentFamily b on a.ID=b.FamilyId");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000113 RID: 275 RVA: 0x000124B8 File Offset: 0x000106B8
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" b.*,[ID],[StudentCode],[Name],[ColumnID],[ColumnPath],[RelationInfo],[NationCode],[WorkUnit],[CurrentAddress],[RegisterPlace],[TelPhone],[IsGuardian],[CardTypeCode],[IdCardNo],[Duty],[UserId],[UserName] ");
			stringBuilder.Append(" FROM JC_FamilyInfos a left join JC_StudentFamily b on a.ID=b.FamilyId");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000114 RID: 276 RVA: 0x00012564 File Offset: 0x00010764
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM JC_FamilyInfos a left join JC_StudentFamily b on a.ID=b.FamilyId");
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

		// Token: 0x06000115 RID: 277 RVA: 0x000125D8 File Offset: 0x000107D8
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
				stringBuilder.Append("order by T.ID desc");
			}
			stringBuilder.Append(")AS Row, T.*  from JC_FamilyInfos T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000116 RID: 278 RVA: 0x0001269C File Offset: 0x0001089C
		public DataSet GetFamily(int columnId, string keyword, List<string> classIdList)
		{
			StringBuilder stringBuilder = new StringBuilder();
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@keyword", SqlDbType.NVarChar, 50)
			};
			array[0].Value = columnId;
			array[1].Value = keyword;
			stringBuilder.Append("select a.UserName,a.Name,a.ID,c.ClassName,a.TelPhone,a.UserId,d.RelationCode from");
			stringBuilder.Append(" JC_FamilyInfos a left join  JC_StudentFamily d on a.ID=d.FamilyId left join JC_StudentInfos b on d.StudentId=b.ID left join JC_ClassInfos c on b.ClassID=c.ID ");
			stringBuilder.Append("where UserId is not null and b.ColumnId=@ColumnId ");
			if (classIdList != null && classIdList.Count > 0)
			{
				StringBuilder stringBuilder2 = new StringBuilder();
				foreach (string text in classIdList)
				{
					if (!string.IsNullOrEmpty(text))
					{
						stringBuilder2.Append("'" + text + "',");
					}
				}
				if (stringBuilder2.Length > 0)
				{
					stringBuilder2.Remove(stringBuilder2.Length - 1, 1);
					stringBuilder.Append(" and b.ClassID in (" + stringBuilder2 + ")");
				}
			}
			stringBuilder.Append(" and Name like @keyword+'%'");
			return DbHelperSQL.Query(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000117 RID: 279 RVA: 0x00012808 File Offset: 0x00010A08
		public DataSet GetFamily(int columnId, string keyword, Guid gradeId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@GradeId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@keyword", SqlDbType.NVarChar, 50)
			};
			array[0].Value = columnId;
			array[1].Value = gradeId;
			array[2].Value = keyword;
			stringBuilder.Append("select a.UserName,a.Name,a.ID,c.GradeName,a.TelPhone,b.ClassID,d.RelationCode from");
			stringBuilder.Append(" JC_FamilyInfos a left join JC_StudentFamily d on a.ID=d.FamilyId left join JC_StudentInfos b on d.StudentId=b.ID left join JC_GradeInfos c on b.GradeID=c.ID ");
			stringBuilder.Append("where UserId is not null and b.ColumnId=@ColumnId and c.ID=@GradeId");
			stringBuilder.Append(" and Name like @keyword+'%'");
			return DbHelperSQL.Query(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000118 RID: 280 RVA: 0x000128C8 File Offset: 0x00010AC8
		public JC_FamilyInfos GetModelByUserId(string UserId)
		{
			JC_FamilyInfos jc_FamilyInfos = new JC_FamilyInfos();
			DataSet list = this.GetList(string.Format(" UserId='{0}' ", UserId));
			JC_FamilyInfos result;
			if (list.Tables[0].Rows.Count > 0)
			{
				result = this.DataRowToModel(list.Tables[0].Rows[0]);
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06000119 RID: 281 RVA: 0x00012938 File Offset: 0x00010B38
		public JC_FamilyInfos GetModel(string Name, string MobilePhone)
		{
			JC_FamilyInfos jc_FamilyInfos = new JC_FamilyInfos();
			DataSet list = this.GetList(string.Format(" Name='{0}' and TelPhone='{1}' ", Name, MobilePhone));
			JC_FamilyInfos result;
			if (list.Tables[0].Rows.Count > 0)
			{
				result = this.DataRowToModel(list.Tables[0].Rows[0]);
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x0600011A RID: 282 RVA: 0x000129A8 File Offset: 0x00010BA8
		public JC_FamilyInfos GetModel(Guid ID, Guid StuId)
		{
			JC_FamilyInfos jc_FamilyInfos = new JC_FamilyInfos();
			DataSet listByStudentId = this.GetListByStudentId(string.Format(" ID='{0}' and StudentId='{1}' ", ID, StuId));
			JC_FamilyInfos result;
			if (listByStudentId.Tables[0].Rows.Count > 0)
			{
				result = this.DataRowToModel(listByStudentId.Tables[0].Rows[0]);
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x0600011B RID: 283 RVA: 0x00012A20 File Offset: 0x00010C20
		public DataSet GetListByStudentId(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select d.*,[ID],[StudentCode],[Name],[ColumnID],[ColumnPath],[RelationInfo],[NationCode],[WorkUnit],[CurrentAddress],[RegisterPlace],[TelPhone],[IsGuardian],[CardTypeCode],[IdCardNo],[Duty],[UserId],[UserName] ");
			stringBuilder.Append(" FROM JC_FamilyInfos a left join   JC_StudentFamily d on a.ID=d.FamilyId ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600011C RID: 284 RVA: 0x00012A88 File Offset: 0x00010C88
		public DataSet GetListByStudentId(Guid studentId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select d.*,[ID],a.[StudentCode],a.[Name],a.[ColumnID],a.[ColumnPath],a.[RelationInfo],a.[NationCode],a.[WorkUnit],a.[CurrentAddress],a.[RegisterPlace],a.[TelPhone],a.[IsGuardian],a.[CardTypeCode],a.[IdCardNo],a.[Duty],a.[UserId],a.[UserName],e.DPassword ");
			stringBuilder.Append(" FROM JC_FamilyInfos a left join JC_StudentFamily d on a.ID=d.FamilyId left join aspnet_Membership e on a.UserId=e.UserId");
			stringBuilder.Append(" where d.StudentId=@StudentId and a.UserId is not null");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@StudentId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = studentId;
			return DbHelperSQL.Query(stringBuilder.ToString(), array, null);
		}

		// Token: 0x0600011D RID: 285 RVA: 0x00012AFC File Offset: 0x00010CFC
		public int GetRecordStuFamily(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM JC_StudentFamily");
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

		// Token: 0x0600011E RID: 286 RVA: 0x00012B70 File Offset: 0x00010D70
		public bool AddStuFamily(Guid StudentId, Guid FamilyId, string Relation)
		{
			if (this.GetRecordCount(string.Format("StudentId='{0}' AND FamilyId='{1}'", StudentId, FamilyId)) == 0)
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append("insert into JC_StudentFamily(");
				stringBuilder.Append("StudentId,FamilyId,RelationCode)");
				stringBuilder.Append(" values (");
				stringBuilder.Append("@StudentId,@FamilyId,@Relation)");
				SqlParameter[] array = new SqlParameter[]
				{
					new SqlParameter("@StudentId", SqlDbType.UniqueIdentifier, 16),
					new SqlParameter("@FamilyId", SqlDbType.UniqueIdentifier, 16),
					new SqlParameter("@Relation", SqlDbType.NVarChar, 10)
				};
				array[0].Value = StudentId;
				array[1].Value = FamilyId;
				array[2].Value = Relation;
				int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
				if (num > 0)
				{
					return true;
				}
			}
			else
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append("update JC_StudentFamily ");
				stringBuilder.Append("set RelationCode=@Relation ");
				stringBuilder.Append(" where StudentId=@StudentId and FamilyId=@FamilyId");
				SqlParameter[] array = new SqlParameter[]
				{
					new SqlParameter("@StudentId", SqlDbType.UniqueIdentifier, 16),
					new SqlParameter("@FamilyId", SqlDbType.UniqueIdentifier, 16),
					new SqlParameter("@Relation", SqlDbType.NVarChar, 10)
				};
				array[0].Value = StudentId;
				array[1].Value = FamilyId;
				array[2].Value = Relation;
				int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
				if (num > 0)
				{
					return true;
				}
			}
			return false;
		}
	}
}
