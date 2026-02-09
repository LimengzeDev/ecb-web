using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using XSDA.Model;
using YunEdu.DBUtility;

namespace XSDA.BLL
{
	// Token: 0x02000011 RID: 17
	public class DA_XS_GrowAttachment
	{
		// Token: 0x060000CF RID: 207 RVA: 0x0000C3D0 File Offset: 0x0000A5D0
		public bool Exists(Guid ID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			int num2;
			int num = DbHelperSQL.RunProcedure("UP_DA_XS_GrowAttachment_Exists", array, out num2, null);
			return num == 1;
		}

		// Token: 0x060000D0 RID: 208 RVA: 0x0000C41C File Offset: 0x0000A61C
		public bool Add(DA_XS_GrowAttachment model)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@RelationId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SchoolColumnId", SqlDbType.Int, 4),
				new SqlParameter("@SchoolColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@FilePath", SqlDbType.NVarChar, 255),
				new SqlParameter("@FileName", SqlDbType.NVarChar, 50),
				new SqlParameter("@UploadTime", SqlDbType.DateTime),
				new SqlParameter("@FileType", SqlDbType.Int, 4),
				new SqlParameter("@SchoolYear", SqlDbType.NVarChar, 10),
				new SqlParameter("@CreatorUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreatorName", SqlDbType.NVarChar, 50)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.RelationId;
			array[2].Value = model.SchoolColumnId;
			array[3].Value = model.SchoolColumnPath;
			array[4].Value = model.FilePath;
			array[5].Value = model.FileName;
			array[6].Value = model.UploadTime;
			array[7].Value = model.FileType;
			array[8].Value = model.SchoolYear;
			array[9].Value = model.CreatorUserId;
			array[10].Value = model.CreatorName;
			int num;
			DbHelperSQL.RunProcedure("UP_DA_XS_GrowAttachment_ADD", array, out num, null);
			return num > 0;
		}

		// Token: 0x060000D1 RID: 209 RVA: 0x0000C5BC File Offset: 0x0000A7BC
		public bool Update(DA_XS_GrowAttachment model)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@RelationId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SchoolColumnId", SqlDbType.Int, 4),
				new SqlParameter("@SchoolColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@FilePath", SqlDbType.NVarChar, 255),
				new SqlParameter("@FileName", SqlDbType.NVarChar, 50),
				new SqlParameter("@UploadTime", SqlDbType.DateTime),
				new SqlParameter("@FileType", SqlDbType.Int, 4),
				new SqlParameter("@SchoolYear", SqlDbType.NVarChar, 10),
				new SqlParameter("@CreatorUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreatorName", SqlDbType.NVarChar, 50)
			};
			array[0].Value = model.ID;
			array[1].Value = model.RelationId;
			array[2].Value = model.SchoolColumnId;
			array[3].Value = model.SchoolColumnPath;
			array[4].Value = model.FilePath;
			array[5].Value = model.FileName;
			array[6].Value = model.UploadTime;
			array[7].Value = model.FileType;
			array[8].Value = model.SchoolYear;
			array[9].Value = model.CreatorUserId;
			array[10].Value = model.CreatorName;
			DbHelperSQL.RunProcedure("UP_DA_XS_GrowAttachment_Update", array, out num, null);
			return num > 0;
		}

		// Token: 0x060000D2 RID: 210 RVA: 0x0000C760 File Offset: 0x0000A960
		public bool Delete(Guid ID)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			DbHelperSQL.RunProcedure("UP_DA_XS_GrowAttachment_Delete", array, out num, null);
			return num > 0;
		}

		// Token: 0x060000D3 RID: 211 RVA: 0x0000C7B0 File Offset: 0x0000A9B0
		public bool DeleteByRelationId(Guid ID)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@RelationId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			DbHelperSQL.RunProcedure("UP_DA_XS_GrowAttachment_DeleteByRelationId", array, out num, null);
			return num > 0;
		}

		// Token: 0x060000D4 RID: 212 RVA: 0x0000C800 File Offset: 0x0000AA00
		public bool DeleteList(string IDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from DA_XS_GrowAttachment ");
			stringBuilder.Append(" where ID in (" + IDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x060000D5 RID: 213 RVA: 0x0000C84C File Offset: 0x0000AA4C
		public DA_XS_GrowAttachment GetModel(Guid ID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			new DA_XS_GrowAttachment();
			DataSet dataSet = DbHelperSQL.RunProcedure("UP_DA_XS_GrowAttachment_GetModel", array, "ds", null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x060000D6 RID: 214 RVA: 0x0000C8D4 File Offset: 0x0000AAD4
		public DA_XS_GrowAttachment DataRowToModel(DataRow row)
		{
			DA_XS_GrowAttachment da_XS_GrowAttachment = new DA_XS_GrowAttachment();
			if (row != null)
			{
				if (row["ID"] != null && row["ID"].ToString() != "")
				{
					da_XS_GrowAttachment.ID = new Guid(row["ID"].ToString());
				}
				if (row["RelationId"] != null && row["RelationId"].ToString() != "")
				{
					da_XS_GrowAttachment.RelationId = new Guid(row["RelationId"].ToString());
				}
				if (row["SchoolColumnId"] != null && row["SchoolColumnId"].ToString() != "")
				{
					da_XS_GrowAttachment.SchoolColumnId = new int?(int.Parse(row["SchoolColumnId"].ToString()));
				}
				if (row["SchoolColumnPath"] != null)
				{
					da_XS_GrowAttachment.SchoolColumnPath = row["SchoolColumnPath"].ToString();
				}
				if (row["FilePath"] != null)
				{
					da_XS_GrowAttachment.FilePath = row["FilePath"].ToString();
				}
				if (row["FileName"] != null)
				{
					da_XS_GrowAttachment.FileName = row["FileName"].ToString();
				}
				if (row["UploadTime"] != null && row["UploadTime"].ToString() != "")
				{
					da_XS_GrowAttachment.UploadTime = new DateTime?(DateTime.Parse(row["UploadTime"].ToString()));
				}
				if (row["FileType"] != null && row["FileType"].ToString() != "")
				{
					da_XS_GrowAttachment.FileType = new int?(int.Parse(row["FileType"].ToString()));
				}
				if (row["SchoolYear"] != null)
				{
					da_XS_GrowAttachment.SchoolYear = row["SchoolYear"].ToString();
				}
				if (row["CreatorUserId"] != null && row["CreatorUserId"].ToString() != "")
				{
					da_XS_GrowAttachment.CreatorUserId = new Guid(row["CreatorUserId"].ToString());
				}
				if (row["CreatorName"] != null)
				{
					da_XS_GrowAttachment.CreatorName = row["CreatorName"].ToString();
				}
			}
			return da_XS_GrowAttachment;
		}

		// Token: 0x060000D7 RID: 215 RVA: 0x0000CB44 File Offset: 0x0000AD44
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select * ");
			stringBuilder.Append(" FROM DA_XS_GrowAttachment ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060000D8 RID: 216 RVA: 0x0000CBA0 File Offset: 0x0000ADA0
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" * ");
			stringBuilder.Append(" FROM DA_XS_GrowAttachment ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060000D9 RID: 217 RVA: 0x0000CC38 File Offset: 0x0000AE38
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM DA_XS_GrowAttachment ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), null);
			if (single == null)
			{
				return 0;
			}
			return Convert.ToInt32(single);
		}

		// Token: 0x060000DA RID: 218 RVA: 0x0000CC94 File Offset: 0x0000AE94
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
			stringBuilder.Append(")AS Row, T.*  from DA_XS_GrowAttachment T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060000DB RID: 219 RVA: 0x0000CD48 File Offset: 0x0000AF48
		public DataSet GetList(string strWhere, string field)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (!string.IsNullOrEmpty(field))
			{
				stringBuilder.Append(field);
			}
			stringBuilder.Append(" FROM DA_XS_GrowAttachment ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060000DC RID: 220 RVA: 0x0000CDB4 File Offset: 0x0000AFB4
		public DataSet GetList(string strWhere, string field, string tabName)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (!string.IsNullOrEmpty(field))
			{
				stringBuilder.Append(field);
			}
			stringBuilder.Append(" FROM  " + tabName);
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}
	}
}
