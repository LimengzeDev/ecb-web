using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.DBUtility;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.SQLServerDAL
{
	// Token: 0x02000017 RID: 23
	public class JC_GradeSubjectConfig : IJC_GradeSubjectConfig
	{
		// Token: 0x0600013C RID: 316 RVA: 0x00014204 File Offset: 0x00012404
		public bool Exists(Guid ID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			int num2;
			int num = DbHelperSQL.RunProcedure("UP_JC_GradeSubjectConfig_Exists", array, out num2, null);
			return num == 1;
		}

		// Token: 0x0600013D RID: 317 RVA: 0x00014268 File Offset: 0x00012468
		public bool Add(JC_GradeSubjectConfig model)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@GradeCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@SubjectCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@PropertyCode", SqlDbType.NVarChar, 10)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.ColumnId;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.GradeCode;
			array[4].Value = model.SubjectCode;
			array[5].Value = model.PropertyCode;
			int num;
			DbHelperSQL.RunProcedure("UP_JC_GradeSubjectConfig_ADD", array, out num, null);
			return num > 0;
		}

		// Token: 0x0600013E RID: 318 RVA: 0x00014370 File Offset: 0x00012570
		public bool Update(JC_GradeSubjectConfig model)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@GradeCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@SubjectCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@PropertyCode", SqlDbType.NVarChar, 10)
			};
			array[0].Value = model.ID;
			array[1].Value = model.ColumnId;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.GradeCode;
			array[4].Value = model.SubjectCode;
			array[5].Value = model.PropertyCode;
			DbHelperSQL.RunProcedure("UP_JC_GradeSubjectConfig_Update", array, out num, null);
			return num > 0;
		}

		// Token: 0x0600013F RID: 319 RVA: 0x00014478 File Offset: 0x00012678
		public bool Delete(Guid ID)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			DbHelperSQL.RunProcedure("UP_JC_GradeSubjectConfig_Delete", array, out num, null);
			return num > 0;
		}

		// Token: 0x06000140 RID: 320 RVA: 0x000144D8 File Offset: 0x000126D8
		public bool DeleteList(string IDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from JC_GradeSubjectConfig ");
			stringBuilder.Append(" where ID in (" + IDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000141 RID: 321 RVA: 0x00014534 File Offset: 0x00012734
		public JC_GradeSubjectConfig GetModel(Guid ID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			JC_GradeSubjectConfig jc_GradeSubjectConfig = new JC_GradeSubjectConfig();
			DataSet dataSet = DbHelperSQL.RunProcedure("UP_JC_GradeSubjectConfig_GetModel", array, "ds", null);
			JC_GradeSubjectConfig result;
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

		// Token: 0x06000142 RID: 322 RVA: 0x000145D0 File Offset: 0x000127D0
		public JC_GradeSubjectConfig DataRowToModel(DataRow row)
		{
			JC_GradeSubjectConfig jc_GradeSubjectConfig = new JC_GradeSubjectConfig();
			if (row != null)
			{
				if (row["ID"] != null && row["ID"].ToString() != "")
				{
					jc_GradeSubjectConfig.ID = new Guid(row["ID"].ToString());
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					jc_GradeSubjectConfig.ColumnId = new int?(int.Parse(row["ColumnId"].ToString()));
				}
				if (row["ColumnPath"] != null)
				{
					jc_GradeSubjectConfig.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["GradeCode"] != null)
				{
					jc_GradeSubjectConfig.GradeCode = row["GradeCode"].ToString();
				}
				if (row["SubjectCode"] != null)
				{
					jc_GradeSubjectConfig.SubjectCode = row["SubjectCode"].ToString();
				}
				if (row["PropertyCode"] != null)
				{
					jc_GradeSubjectConfig.PropertyCode = row["PropertyCode"].ToString();
				}
			}
			return jc_GradeSubjectConfig;
		}

		// Token: 0x06000143 RID: 323 RVA: 0x00014748 File Offset: 0x00012948
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ID,ColumnId,ColumnPath,GradeCode,SubjectCode,PropertyCode ");
			stringBuilder.Append(" FROM JC_GradeSubjectConfig ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000144 RID: 324 RVA: 0x000147B0 File Offset: 0x000129B0
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" ID,ColumnId,ColumnPath,GradeCode,SubjectCode,PropertyCode ");
			stringBuilder.Append(" FROM JC_GradeSubjectConfig ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000145 RID: 325 RVA: 0x0001485C File Offset: 0x00012A5C
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM JC_GradeSubjectConfig ");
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

		// Token: 0x06000146 RID: 326 RVA: 0x000148D0 File Offset: 0x00012AD0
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
			stringBuilder.Append(")AS Row, T.*  from JC_GradeSubjectConfig T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000147 RID: 327 RVA: 0x00014994 File Offset: 0x00012B94
		public DataSet GetSubjectByGradeID(string GradeID, string fldName, bool IsTestSubject)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(" SELECT ");
			if (fldName.Trim() == "")
			{
				stringBuilder.Append(" * ");
			}
			else
			{
				stringBuilder.Append(fldName);
			}
			stringBuilder.Append(" FROM JC_GradeSubjectConfig ");
			stringBuilder.Append(" inner JOIN JC_GradeInfos ON JC_GradeInfos.GradeCode = JC_GradeSubjectConfig.GradeCode AND JC_GradeInfos.SchoolColumnId = JC_GradeSubjectConfig.ColumnId ");
			stringBuilder.Append(" inner JOIN Site_Dictionary ON Site_Dictionary.DictTypeId=28 AND Site_Dictionary.DictValue=JC_GradeSubjectConfig.SubjectCode ");
			if (!string.IsNullOrEmpty(GradeID))
			{
				stringBuilder.Append(" WHERE JC_GradeInfos.ID = '" + GradeID + "' ");
			}
			if (!IsTestSubject)
			{
				stringBuilder.Append(" and DictText!='文综' and DictText!='理综'");
			}
			return DbHelperSQL.Query(stringBuilder.ToString() + " ORDER BY DictTextOrder", null);
		}

		// Token: 0x06000148 RID: 328 RVA: 0x00014A5C File Offset: 0x00012C5C
		public DataSet GetSubjectByClassID(string ClassID, string fldName, bool IsTestSubject)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(" SELECT ");
			if (fldName.Trim() == "")
			{
				stringBuilder.Append(" * ");
			}
			else
			{
				stringBuilder.Append(fldName);
			}
			stringBuilder.Append(" FROM JC_GradeSubjectConfig ");
			stringBuilder.Append(" JOIN Site_Dictionary ON Site_Dictionary.DictValue=JC_GradeSubjectConfig.SubjectCode AND Site_Dictionary.DictTypeId=28 inner JOIN JC_GradeInfos ON JC_GradeSubjectConfig.GradeCode=JC_GradeInfos.GradeCode inner JOIN JC_ClassInfos ON JC_ClassInfos.GradeId = JC_GradeInfos.ID AND (JC_GradeSubjectConfig.PropertyCode in (JC_ClassInfos.ClassPropertyCode,'3') OR JC_ClassInfos.ClassPropertyCode IN (PropertyCode,'3')) AND JC_GradeSubjectConfig.ColumnId=JC_ClassInfos.SchoolId ");
			if (!string.IsNullOrEmpty(ClassID))
			{
				stringBuilder.Append(" WHERE JC_ClassInfos.ID='" + ClassID + "' ");
			}
			if (!IsTestSubject)
			{
				stringBuilder.Append(" and DictText!='文综' and DictText!='理综'");
			}
			return DbHelperSQL.Query(stringBuilder.ToString() + " ORDER BY DictTextOrder", null);
		}
	}
}
