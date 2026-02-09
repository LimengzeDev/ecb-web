using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.DBUtility;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.SQLServerDAL
{
	// Token: 0x02000066 RID: 102
	public class YWDA_Info : IYWDA_Info
	{
		// Token: 0x06000587 RID: 1415 RVA: 0x0005EE18 File Offset: 0x0005D018
		public bool Exists(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from YWDA_Info");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000588 RID: 1416 RVA: 0x0005EE80 File Offset: 0x0005D080
		public bool Add(YWDA_Info model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into YWDA_Info(");
			stringBuilder.Append("ID,ProjectId,ProjectValue,[Group],UserId,Cname,RecordDate,ColumnId,ColumnPath,TermId,Creator,CreateTime)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@ID,@ProjectId,@ProjectValue,@Group,@UserId,@Cname,@RecordDate,@ColumnId,@ColumnPath,@TermId,@Creator,@CreateTime)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ProjectId", SqlDbType.Int, 4),
				new SqlParameter("@ProjectValue", SqlDbType.NVarChar, -1),
				new SqlParameter("@Group", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Cname", SqlDbType.NVarChar, 100),
				new SqlParameter("@RecordDate", SqlDbType.DateTime),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@TermId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Creator", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateTime", SqlDbType.DateTime)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.ProjectId;
			array[2].Value = model.ProjectValue;
			array[3].Value = model.Group;
			array[4].Value = model.UserId;
			array[5].Value = model.Cname;
			array[6].Value = model.RecordDate;
			array[7].Value = model.ColumnId;
			array[8].Value = model.ColumnPath;
			array[9].Value = model.Creator;
			array[10].Value = model.Creator;
			array[11].Value = model.CreateTime;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000589 RID: 1417 RVA: 0x0005F0AC File Offset: 0x0005D2AC
		public bool Update(YWDA_Info model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update YWDA_Info set ");
			stringBuilder.Append("ProjectId=@ProjectId,");
			stringBuilder.Append("ProjectValue=@ProjectValue,");
			stringBuilder.Append("[Group]=@Group,");
			stringBuilder.Append("UserId=@UserId,");
			stringBuilder.Append("Cname=@Cname,");
			stringBuilder.Append("RecordDate=@RecordDate,");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("TermId=@TermId,");
			stringBuilder.Append("Creator=@Creator,");
			stringBuilder.Append("CreateTime=@CreateTime");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ProjectId", SqlDbType.Int, 4),
				new SqlParameter("@ProjectValue", SqlDbType.NVarChar, -1),
				new SqlParameter("@Group", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Cname", SqlDbType.NVarChar, 100),
				new SqlParameter("@RecordDate", SqlDbType.DateTime),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@TermId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Creator", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ProjectId;
			array[1].Value = model.ProjectValue;
			array[2].Value = model.Group;
			array[3].Value = model.UserId;
			array[4].Value = model.Cname;
			array[5].Value = model.RecordDate;
			array[6].Value = model.ColumnId;
			array[7].Value = model.ColumnPath;
			array[8].Value = model.TermId;
			array[9].Value = model.Creator;
			array[10].Value = model.CreateTime;
			array[11].Value = model.ID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600058A RID: 1418 RVA: 0x0005F344 File Offset: 0x0005D544
		public bool DeleteList(string IDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from YWDA_Info ");
			stringBuilder.Append(" where ID in (" + IDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x0600058B RID: 1419 RVA: 0x0005F3A0 File Offset: 0x0005D5A0
		public YWDA_Info GetModel(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 ID,ProjectId,ProjectValue,[Group],UserId,Cname,RecordDate,ColumnId,ColumnPath,TermId,Creator,CreateTime from YWDA_Info ");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			YWDA_Info ywda_Info = new YWDA_Info();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			YWDA_Info result;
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

		// Token: 0x0600058C RID: 1420 RVA: 0x0005F458 File Offset: 0x0005D658
		public YWDA_Info DataRowToModel(DataRow row)
		{
			YWDA_Info ywda_Info = new YWDA_Info();
			if (row != null)
			{
				if (row["ID"] != null && row["ID"].ToString() != "")
				{
					ywda_Info.ID = new Guid(row["ID"].ToString());
				}
				if (row["ProjectId"] != null && row["ProjectId"].ToString() != "")
				{
					ywda_Info.ProjectId = new int?(int.Parse(row["ProjectId"].ToString()));
				}
				if (row["ProjectValue"] != null)
				{
					ywda_Info.ProjectValue = row["ProjectValue"].ToString();
				}
				if (row["Group"] != null && row["Group"].ToString() != "")
				{
					ywda_Info.Group = new Guid(row["Group"].ToString());
				}
				if (row["UserId"] != null && row["UserId"].ToString() != "")
				{
					ywda_Info.UserId = new Guid(row["UserId"].ToString());
				}
				if (row["Cname"] != null)
				{
					ywda_Info.Cname = row["Cname"].ToString();
				}
				if (row["RecordDate"] != null && row["RecordDate"].ToString() != "")
				{
					ywda_Info.RecordDate = new DateTime?(DateTime.Parse(row["RecordDate"].ToString()));
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					ywda_Info.ColumnId = new int?(int.Parse(row["ColumnId"].ToString()));
				}
				if (row["ColumnPath"] != null)
				{
					ywda_Info.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["TermId"] != null && row["TermId"].ToString() != "")
				{
					ywda_Info.TermId = new Guid(row["TermId"].ToString());
				}
				if (row["Creator"] != null && row["Creator"].ToString() != "")
				{
					ywda_Info.Creator = new Guid(row["Creator"].ToString());
				}
				if (row["CreateTime"] != null && row["CreateTime"].ToString() != "")
				{
					ywda_Info.CreateTime = new DateTime?(DateTime.Parse(row["CreateTime"].ToString()));
				}
			}
			return ywda_Info;
		}

		// Token: 0x0600058D RID: 1421 RVA: 0x0005F7E4 File Offset: 0x0005D9E4
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ID,ProjectId,ProjectValue,[Group],UserId,Cname,RecordDate,ColumnId,ColumnPath,TermId,Creator,CreateTime ");
			stringBuilder.Append(" FROM YWDA_Info ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600058E RID: 1422 RVA: 0x0005F84C File Offset: 0x0005DA4C
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" ID,ProjectId,ProjectValue,[Group],UserId,Cname,RecordDate,ColumnId,ColumnPath,TermId,Creator,CreateTime ");
			stringBuilder.Append(" FROM YWDA_Info ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600058F RID: 1423 RVA: 0x0005F8F8 File Offset: 0x0005DAF8
		public bool Delete(Guid UserId, Guid TermId, int Project)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from YWDA_Info ");
			stringBuilder.Append(string.Format(" where UserId = '{0}' and TermId='{1}' AND (ProjectId in(select ID from YWDA_Project where ParentId={2}) or ProjectId='{2}')", UserId, TermId, Project));
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000590 RID: 1424 RVA: 0x0005F960 File Offset: 0x0005DB60
		public bool Delete(Guid UserId, Guid TermId, int Project, DateTime dt)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from YWDA_Info ");
			stringBuilder.Append(string.Format(" where UserId = '{0}' and TermId='{1}' AND (ProjectId in(select ID from YWDA_Project where ParentId={2}) or ProjectId='{2}') and RecordDate='{3}'", new object[]
			{
				UserId,
				TermId,
				Project,
				dt
			}));
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000591 RID: 1425 RVA: 0x0005F9E4 File Offset: 0x0005DBE4
		public DataSet GetListByGroup(Guid Group)
		{
			string sqlstring = "select a.*,b.Name ProjectName from (select * from YWDA_Info where [Group]='" + Group + "')a left join YWDA_Project b on a.ProjectId=b.ID order by a.ProjectId";
			return DbHelperSQL.Query(sqlstring, null);
		}

		// Token: 0x06000592 RID: 1426 RVA: 0x0005FA14 File Offset: 0x0005DC14
		public int GetRecordCount(string ShowField, string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (ShowField == "")
			{
				ShowField = "*";
			}
			stringBuilder.Append("select count(1) FROM (SELECT " + ShowField + " FROM YWDA_Info");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(")a ");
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

		// Token: 0x06000593 RID: 1427 RVA: 0x0005FABC File Offset: 0x0005DCBC
		public DataSet GetListByPage(string tblName, int PageSize, int PageIndex, string ShowField, string strWhere, string OrderField)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@tblName", SqlDbType.NVarChar, -1),
				new SqlParameter("@PageSize", SqlDbType.Int),
				new SqlParameter("@PageIndex", SqlDbType.Int),
				new SqlParameter("@ShowField", SqlDbType.NVarChar, 1000),
				new SqlParameter("@OrderField", SqlDbType.NVarChar, 1000),
				new SqlParameter("@strWhere", SqlDbType.NVarChar, -1)
			};
			array[0].Value = tblName;
			array[1].Value = PageSize;
			array[2].Value = PageIndex;
			array[3].Value = ShowField;
			array[4].Value = OrderField;
			array[5].Value = strWhere;
			return DbHelperSQL.RunProcedure("UP_GetListByPage_Distinct", array, tblName, 3600, null);
		}

		// Token: 0x06000594 RID: 1428 RVA: 0x0005FB98 File Offset: 0x0005DD98
		public bool Delete(Guid GroupID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from YWDA_Info ");
			stringBuilder.Append(" where [Group]=@Group ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Group", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = GroupID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}
	}
}
