using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.API.Common;
using ECB.API.Model;

namespace ECB.API.BLL
{
	// Token: 0x0200004C RID: 76
	public class JC_FamilyInfos
	{
		// Token: 0x060004FC RID: 1276 RVA: 0x00049F08 File Offset: 0x00048108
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

		// Token: 0x060004FD RID: 1277 RVA: 0x00049F6C File Offset: 0x0004816C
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

		// Token: 0x060004FE RID: 1278 RVA: 0x0004A21C File Offset: 0x0004841C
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

		// Token: 0x060004FF RID: 1279 RVA: 0x0004A4D0 File Offset: 0x000486D0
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

		// Token: 0x06000500 RID: 1280 RVA: 0x0004A530 File Offset: 0x00048730
		public bool DeleteList(string IDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from JC_FamilyInfos ");
			stringBuilder.Append(" where ID in (" + IDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000501 RID: 1281 RVA: 0x0004A58C File Offset: 0x0004878C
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

		// Token: 0x06000502 RID: 1282 RVA: 0x0004A5F8 File Offset: 0x000487F8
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

		// Token: 0x06000503 RID: 1283 RVA: 0x0004AA00 File Offset: 0x00048C00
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

		// Token: 0x06000504 RID: 1284 RVA: 0x0004AA68 File Offset: 0x00048C68
		public DataSet GetFamilyList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT * FROM JC_FamilyInfos");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000505 RID: 1285 RVA: 0x0004AAC4 File Offset: 0x00048CC4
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

		// Token: 0x06000506 RID: 1286 RVA: 0x0004AB70 File Offset: 0x00048D70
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

		// Token: 0x06000507 RID: 1287 RVA: 0x0004ABE4 File Offset: 0x00048DE4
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

		// Token: 0x06000508 RID: 1288 RVA: 0x0004ACA8 File Offset: 0x00048EA8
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

		// Token: 0x06000509 RID: 1289 RVA: 0x0004AE14 File Offset: 0x00049014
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

		// Token: 0x0600050A RID: 1290 RVA: 0x0004AED4 File Offset: 0x000490D4
		public DataSet GetFamilybyclass(int columnId, string keyword, Guid ClassID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ClassID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@keyword", SqlDbType.NVarChar, 50)
			};
			array[0].Value = columnId;
			array[1].Value = ClassID;
			array[2].Value = keyword;
			stringBuilder.Append("select a.UserName,a.Name,a.ID,a.TelPhone,b.Photo,e.ClassName, d.RelationCode ,b.StudentName");
			stringBuilder.Append(" from JC_FamilyInfos a left join JC_StudentFamily d on a.ID=d.FamilyId left join JC_StudentInfos b on d.StudentId=b.ID LEFT JOIN JC_ClassInfos e ON b.ClassID = e.ID");
			stringBuilder.Append(" where UserId is not null and b.ColumnId=@ColumnId and e.ID=@ClassID");
			stringBuilder.Append(" and Name like @keyword+'%'");
			return DbHelperSQL.Query(stringBuilder.ToString(), array, null);
		}

		// Token: 0x0600050B RID: 1291 RVA: 0x0004AF94 File Offset: 0x00049194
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

		// Token: 0x0600050C RID: 1292 RVA: 0x0004B004 File Offset: 0x00049204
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

		// Token: 0x0600050D RID: 1293 RVA: 0x0004B074 File Offset: 0x00049274
		public JC_FamilyInfos GetModel(string MobilePhone)
		{
			JC_FamilyInfos jc_FamilyInfos = new JC_FamilyInfos();
			DataSet list = this.GetList(string.Format("TelPhone='{0}' ", MobilePhone));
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

		// Token: 0x0600050E RID: 1294 RVA: 0x0004B0E4 File Offset: 0x000492E4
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

		// Token: 0x0600050F RID: 1295 RVA: 0x0004B15C File Offset: 0x0004935C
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

		// Token: 0x06000510 RID: 1296 RVA: 0x0004B1C4 File Offset: 0x000493C4
		public DataSet GetfamilyListByStudentId(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select d.*,a.*,b.StudentName ");
			stringBuilder.Append(" FROM JC_FamilyInfos a left join   JC_StudentFamily d on a.ID=d.FamilyId   LEFT JOIN  JC_StudentInfos b ON d.StudentId = b.ID ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000511 RID: 1297 RVA: 0x0004B22C File Offset: 0x0004942C
		public DataSet GetListByStudentId(Guid studentId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select d.*,[ID],[Name],d.RelationCode,s.DictText [RelationInfo],[NationCode],[WorkUnit],[CurrentAddress],[RegisterPlace],[TelPhone],[IsGuardian],[CardTypeCode],[Duty],a.[UserId],m.[UserName],m.Photo,s.DictText,m.CreateDate ");
			stringBuilder.Append(" FROM JC_FamilyInfos a left join JC_StudentFamily d on a.ID=d.FamilyId left join aspnet_Membership m on a.UserId=m.UserId left join Site_Dictionary s on d.RelationCode=s.DictValue  and s.DictTypeId=26  ");
			stringBuilder.Append(" where d.StudentId=@StudentId and a.UserId is not null");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@StudentId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = studentId;
			return DbHelperSQL.Query(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000512 RID: 1298 RVA: 0x0004B2A0 File Offset: 0x000494A0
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

		// Token: 0x06000513 RID: 1299 RVA: 0x0004B314 File Offset: 0x00049514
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

		// Token: 0x06000514 RID: 1300 RVA: 0x0004B4D0 File Offset: 0x000496D0
		public DataSet GetGradeList(Guid TermID, string UserName)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(" declare @FamilyId uniqueidentifier \r\n            select @FamilyId=id From JC_FamilyInfos where UserName=@UserName\r\n            select GradeID as ID ,StudentName,ClassID from JC_StudentInfos where id in (select StudentId from JC_StudentFamily where FamilyId=@FamilyId)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserName", SqlDbType.NVarChar, 50)
			};
			array[0].Value = UserName;
			return DbHelperSQL.Query(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000515 RID: 1301 RVA: 0x0004B528 File Offset: 0x00049728
		public DataSet GetClassList(Guid TermID, string UserName)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(" declare @FamilyId uniqueidentifier \r\n            select @FamilyId=id From JC_FamilyInfos where UserName=@UserName\r\n            select ClassID as ID ,StudentName,GradeID from JC_StudentInfos where id in (select StudentId from JC_StudentFamily where FamilyId=@FamilyId)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserName", SqlDbType.NVarChar, 50)
			};
			array[0].Value = UserName;
			return DbHelperSQL.Query(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000516 RID: 1302 RVA: 0x0004B580 File Offset: 0x00049780
		public string GetClassIds(Guid TermID, string UserName)
		{
			List<string> list = new List<string>();
			DataSet classList = this.GetClassList(TermID, UserName);
			if (classList != null && classList.Tables.Count > 0 && classList.Tables[0].Rows.Count > 0)
			{
				foreach (object obj in classList.Tables[0].Rows)
				{
					DataRow dataRow = (DataRow)obj;
					list.Add("'" + dataRow["ID"].ToString() + "'");
				}
			}
			string result;
			if (list.Count > 0)
			{
				result = string.Join(",", list);
			}
			else
			{
				result = "";
			}
			return result;
		}

		// Token: 0x06000517 RID: 1303 RVA: 0x0004B690 File Offset: 0x00049890
		public string GetClassIdsNoSingle(Guid TermID, string UserName)
		{
			List<string> list = new List<string>();
			DataSet classList = this.GetClassList(TermID, UserName);
			if (classList != null && classList.Tables.Count > 0 && classList.Tables[0].Rows.Count > 0)
			{
				foreach (object obj in classList.Tables[0].Rows)
				{
					DataRow dataRow = (DataRow)obj;
					list.Add(dataRow["ID"].ToString() ?? "");
				}
			}
			string result;
			if (list.Count > 0)
			{
				result = string.Join(",", list);
			}
			else
			{
				result = "";
			}
			return result;
		}
	}
}
