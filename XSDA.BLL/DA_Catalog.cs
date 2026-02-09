using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using XSDA.Model;
using YunEdu.BLL;
using YunEdu.DBUtility;
using YunEdu.Model;

namespace XSDA.BLL
{
	// Token: 0x02000002 RID: 2
	public class DA_Catalog
	{
		// Token: 0x06000002 RID: 2 RVA: 0x000020A8 File Offset: 0x000002A8
		public bool Exists(Guid ID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			int num2;
			int num = DbHelperSQL.RunProcedure("UP_DA_Catalog_Exists", array, out num2, null);
			return num == 1;
		}

		// Token: 0x06000003 RID: 3 RVA: 0x000020F4 File Offset: 0x000002F4
		public bool Add(DA_Catalog model)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SchoolColumnId", SqlDbType.Int, 4),
				new SqlParameter("@SchoolColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@StudentId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@TermId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@GradeId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SchoolYear", SqlDbType.NVarChar, 10),
				new SqlParameter("@EduStageCode", SqlDbType.NVarChar, 4),
				new SqlParameter("@TermType", SqlDbType.NVarChar, 1),
				new SqlParameter("@Name", SqlDbType.NVarChar, 100),
				new SqlParameter("@GradeCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@UpdateTime", SqlDbType.DateTime)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.SchoolColumnId;
			array[2].Value = model.SchoolColumnPath;
			array[3].Value = model.StudentId;
			if (model.TermId == Guid.Empty)
			{
				array[4].Value = DBNull.Value;
			}
			else
			{
				array[4].Value = model.TermId;
			}
			if (model.GradeId == Guid.Empty)
			{
				array[5].Value = DBNull.Value;
			}
			else
			{
				array[5].Value = model.GradeId;
			}
			if (model.ClassId == Guid.Empty)
			{
				array[6].Value = DBNull.Value;
			}
			else
			{
				array[6].Value = model.ClassId;
			}
			array[7].Value = model.SchoolYear;
			array[8].Value = model.EduStageCode;
			array[9].Value = model.TermType;
			array[10].Value = model.Name;
			array[11].Value = model.GradeCode;
			array[12].Value = model.CreateTime;
			array[13].Value = model.UpdateTime;
			int num;
			DbHelperSQL.RunProcedure("UP_DA_Catalog_ADD", array, out num, null);
			return num > 0;
		}

		// Token: 0x06000004 RID: 4 RVA: 0x00002360 File Offset: 0x00000560
		public bool Update(DA_Catalog model)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SchoolColumnId", SqlDbType.Int, 4),
				new SqlParameter("@SchoolColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@StudentId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@TermId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@GradeId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SchoolYear", SqlDbType.NVarChar, 10),
				new SqlParameter("@EduStageCode", SqlDbType.NVarChar, 4),
				new SqlParameter("@TermType", SqlDbType.NVarChar, 1),
				new SqlParameter("@Name", SqlDbType.NVarChar, 100),
				new SqlParameter("@GradeCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@UpdateTime", SqlDbType.DateTime)
			};
			array[0].Value = model.ID;
			array[1].Value = model.SchoolColumnId;
			array[2].Value = model.SchoolColumnPath;
			array[3].Value = model.StudentId;
			if (model.TermId == Guid.Empty)
			{
				array[4].Value = DBNull.Value;
			}
			else
			{
				array[4].Value = model.TermId;
			}
			if (model.GradeId == Guid.Empty)
			{
				array[5].Value = DBNull.Value;
			}
			else
			{
				array[5].Value = model.GradeId;
			}
			if (model.ClassId == Guid.Empty)
			{
				array[6].Value = DBNull.Value;
			}
			else
			{
				array[6].Value = model.ClassId;
			}
			array[7].Value = model.SchoolYear;
			array[8].Value = model.EduStageCode;
			array[9].Value = model.TermType;
			array[10].Value = model.Name;
			array[11].Value = model.GradeCode;
			array[12].Value = model.CreateTime;
			array[13].Value = model.UpdateTime;
			DbHelperSQL.RunProcedure("UP_DA_Catalog_Update", array, out num, null);
			return num > 0;
		}

		// Token: 0x06000005 RID: 5 RVA: 0x000025CC File Offset: 0x000007CC
		public bool Delete(Guid ID)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			DbHelperSQL.RunProcedure("UP_DA_Catalog_Delete", array, out num, null);
			return num > 0;
		}

		// Token: 0x06000006 RID: 6 RVA: 0x0000261C File Offset: 0x0000081C
		public bool DeleteList(string IDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from DA_Catalog ");
			stringBuilder.Append(" where ID in (" + IDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000007 RID: 7 RVA: 0x00002668 File Offset: 0x00000868
		public DA_Catalog GetModel(Guid ID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			new DA_Catalog();
			DataSet dataSet = DbHelperSQL.RunProcedure("UP_DA_Catalog_GetModel", array, "ds", null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x06000008 RID: 8 RVA: 0x000026F0 File Offset: 0x000008F0
		public DA_Catalog DataRowToModel(DataRow row)
		{
			DA_Catalog da_Catalog = new DA_Catalog();
			if (row != null)
			{
				if (row["ID"] != null && row["ID"].ToString() != "")
				{
					da_Catalog.ID = new Guid(row["ID"].ToString());
				}
				if (row["SchoolColumnId"] != null && row["SchoolColumnId"].ToString() != "")
				{
					da_Catalog.SchoolColumnId = new int?(int.Parse(row["SchoolColumnId"].ToString()));
				}
				if (row["SchoolColumnPath"] != null)
				{
					da_Catalog.SchoolColumnPath = row["SchoolColumnPath"].ToString();
				}
				if (row["StudentId"] != null && row["StudentId"].ToString() != "")
				{
					da_Catalog.StudentId = new Guid(row["StudentId"].ToString());
				}
				if (row["TermId"] != null && row["TermId"].ToString() != "")
				{
					da_Catalog.TermId = new Guid(row["TermId"].ToString());
				}
				if (row["GradeId"] != null && row["GradeId"].ToString() != "")
				{
					da_Catalog.GradeId = new Guid(row["GradeId"].ToString());
				}
				if (row["ClassId"] != null && row["ClassId"].ToString() != "")
				{
					da_Catalog.ClassId = new Guid(row["ClassId"].ToString());
				}
				if (row["SchoolYear"] != null)
				{
					da_Catalog.SchoolYear = row["SchoolYear"].ToString();
				}
				if (row["EduStageCode"] != null)
				{
					da_Catalog.EduStageCode = row["EduStageCode"].ToString();
				}
				if (row["TermType"] != null)
				{
					da_Catalog.TermType = row["TermType"].ToString();
				}
				if (row["Name"] != null)
				{
					da_Catalog.Name = row["Name"].ToString();
				}
				if (row["GradeCode"] != null)
				{
					da_Catalog.GradeCode = row["GradeCode"].ToString();
				}
				if (row["CreateTime"] != null && row["CreateTime"].ToString() != "")
				{
					da_Catalog.CreateTime = new DateTime?(DateTime.Parse(row["CreateTime"].ToString()));
				}
				if (row["UpdateTime"] != null && row["UpdateTime"].ToString() != "")
				{
					da_Catalog.UpdateTime = new DateTime?(DateTime.Parse(row["UpdateTime"].ToString()));
				}
			}
			return da_Catalog;
		}

		// Token: 0x06000009 RID: 9 RVA: 0x00002A0C File Offset: 0x00000C0C
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ID,SchoolColumnId,SchoolColumnPath,StudentId,TermId,GradeId,ClassId,SchoolYear,EduStageCode,TermType,Name,GradeCode,CreateTime,UpdateTime ");
			stringBuilder.Append(" FROM DA_Catalog ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600000A RID: 10 RVA: 0x00002A68 File Offset: 0x00000C68
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" ID,SchoolColumnId,SchoolColumnPath,StudentId,TermId,GradeId,ClassId,SchoolYear,EduStageCode,TermType,Name,GradeCode,CreateTime,UpdateTime ");
			stringBuilder.Append(" FROM DA_Catalog ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600000B RID: 11 RVA: 0x00002B00 File Offset: 0x00000D00
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM DA_Catalog ");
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

		// Token: 0x0600000C RID: 12 RVA: 0x00002B5C File Offset: 0x00000D5C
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
			stringBuilder.Append(")AS Row, T.*  from DA_Catalog T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600000D RID: 13 RVA: 0x00002C10 File Offset: 0x00000E10
		public bool ModifyCatalog(Guid studentId)
		{
			bool result = false;
			YunEdu.Model.JC_TermInfos jc_TermInfos = new YunEdu.Model.JC_TermInfos();
			this.model_student = this.bll_student.GetModel(studentId);
			if (this.model_student != null)
			{
				DataSet currentTerm = this.bll_term.GetCurrentTerm(this.model_student.ColumnId.ToString());
				if (currentTerm != null && currentTerm.Tables.Count > 0 && currentTerm.Tables[0].Rows.Count > 0)
				{
					jc_TermInfos = this.bll_term.DataTableToList(currentTerm.Tables[0])[0];
					YunEdu.Model.JC_GradeInfos model = this.bll_grade.GetModel(this.model_student.GradeID);
					string strWhere = string.Format("StudentId='{0}' and EduStageCode='{1}' and GradeCode='{2}' and TermType='{3}'", new object[]
					{
						this.model_student.ID,
						model.EduStageCode,
						model.GradeCode,
						jc_TermInfos.TypeCode
					});
					DataSet list = this.GetList(strWhere);
					if (list != null && list.Tables.Count > 0 && list.Tables[0].Rows.Count > 0)
					{
						DA_Catalog da_Catalog = this.DataRowToModel(list.Tables[0].Rows[0]);
						Guid termId = da_Catalog.TermId;
						if (da_Catalog.TermId != Guid.Empty && da_Catalog.GradeId != Guid.Empty && da_Catalog.ClassId != Guid.Empty)
						{
							result = true;
						}
						else
						{
							da_Catalog.TermId = jc_TermInfos.ID;
							da_Catalog.GradeId = model.ID;
							da_Catalog.ClassId = this.model_student.ClassID;
							da_Catalog.SchoolYear = jc_TermInfos.SchoolYear;
							da_Catalog.UpdateTime = new DateTime?(DateTime.Now);
							result = this.Update(da_Catalog);
						}
					}
				}
			}
			return result;
		}

		// Token: 0x0600000E RID: 14 RVA: 0x00002E14 File Offset: 0x00001014
		public void CreateCatalog(Guid studentId)
		{
			this.model_student = this.bll_student.GetModel(studentId);
			YunEdu.Model.JC_GradeInfos model = this.bll_grade.GetModel(this.model_student.GradeID);
			YunEdu.Model.JC_ClassInfos model2 = this.bll_class.GetModel(this.model_student.ClassID);
			DataSet currentTerm = this.bll_term.GetCurrentTerm(this.model_student.ColumnId.ToString());
			YunEdu.Model.JC_TermInfos jc_TermInfos = new YunEdu.Model.JC_TermInfos();
			if (currentTerm != null && currentTerm.Tables.Count > 0 && currentTerm.Tables[0].Rows.Count > 0)
			{
				jc_TermInfos = this.bll_term.DataTableToList(currentTerm.Tables[0])[0];
			}
			if (this.GetRecordCount(string.Concat(new object[]
			{
				"StudentId='",
				studentId,
				"' and EduStageCode=",
				model.EduStageCode
			})) > 0)
			{
				return;
			}
			DataSet list = this.bll_dict.GetList("DictTypeId=40 and DictValue like '" + model.EduStageCode + "%'");
			if (list != null && list.Tables.Count > 0 && list.Tables[0].Rows.Count > 0)
			{
				foreach (object obj in list.Tables[0].Rows)
				{
					DataRow dataRow = (DataRow)obj;
					string str = string.Empty;
					if (dataRow["DictValue"].ToString().StartsWith("2") && model2.Namerule == 2.ToString())
					{
						string a;
						if ((a = dataRow["DictValue"].ToString()) != null)
						{
							if (!(a == "21"))
							{
								if (!(a == "22"))
								{
									if (a == "23")
									{
										str = "九年级";
									}
								}
								else
								{
									str = "八年级";
								}
							}
							else
							{
								str = "七年级";
							}
						}
					}
					else
					{
						str = dataRow["DictText"].ToString();
					}
					for (int i = 1; i <= 2; i++)
					{
						DA_Catalog da_Catalog = new DA_Catalog();
						da_Catalog.SchoolColumnId = this.model_student.ColumnId;
						da_Catalog.SchoolColumnPath = this.model_student.ColumnPath;
						da_Catalog.StudentId = this.model_student.ID;
						if (i == 1)
						{
							da_Catalog.Name = str + "第一学期";
						}
						else
						{
							da_Catalog.Name = str + "第二学期";
						}
						da_Catalog.EduStageCode = model.EduStageCode;
						da_Catalog.TermType = i.ToString();
						da_Catalog.CreateTime = new DateTime?(DateTime.Now);
						da_Catalog.UpdateTime = new DateTime?(DateTime.Now);
						da_Catalog.GradeCode = dataRow["DictValue"].ToString();
						if (da_Catalog.GradeCode.Equals(model.GradeCode))
						{
							da_Catalog.GradeId = model.ID;
							da_Catalog.ClassId = this.model_student.ClassID;
							if (jc_TermInfos.TypeCode == i.ToString())
							{
								da_Catalog.TermId = jc_TermInfos.ID;
								da_Catalog.SchoolYear = jc_TermInfos.SchoolYear;
							}
						}
						this.Add(da_Catalog);
					}
				}
			}
		}

		// Token: 0x0600000F RID: 15 RVA: 0x000031C4 File Offset: 0x000013C4
		public bool CatalogExists(Guid studentId)
		{
			bool result = false;
			YunEdu.Model.JC_TermInfos jc_TermInfos = new YunEdu.Model.JC_TermInfos();
			this.model_student = this.bll_student.GetModel(studentId);
			if (this.model_student != null)
			{
				DataSet currentTerm = this.bll_term.GetCurrentTerm(this.model_student.ColumnId.ToString());
				if (currentTerm != null && currentTerm.Tables.Count > 0 && currentTerm.Tables[0].Rows.Count > 0)
				{
					jc_TermInfos = this.bll_term.DataTableToList(currentTerm.Tables[0])[0];
					YunEdu.Model.JC_GradeInfos model = this.bll_grade.GetModel(this.model_student.GradeID);
					string strWhere = string.Format("StudentId='{0}' and EduStageCode='{1}' and GradeCode='{2}' and TermType='{3}'", new object[]
					{
						this.model_student.ID,
						model.EduStageCode,
						model.GradeCode,
						jc_TermInfos.TypeCode
					});
					if (this.GetRecordCount(strWhere) > 0)
					{
						result = true;
					}
				}
			}
			return result;
		}

		// Token: 0x06000010 RID: 16 RVA: 0x000032DC File Offset: 0x000014DC
		public DA_Catalog GetModel(Guid studentId, Guid termId)
		{
			string.Format("StudentId='{0}' and TermId='{1}'", studentId, termId);
			string sqlstring = "select * from DA_Catalog where StudentId=@StudentId and TermId=@TermId";
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@StudentId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@TermId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = studentId;
			array[1].Value = termId;
			DataSet dataSet = DbHelperSQL.Query(sqlstring, array, null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x04000001 RID: 1
		private YunEdu.BLL.JC_StudentInfos bll_student = new YunEdu.BLL.JC_StudentInfos();

		// Token: 0x04000002 RID: 2
		private YunEdu.BLL.JC_TermInfos bll_term = new YunEdu.BLL.JC_TermInfos();

		// Token: 0x04000003 RID: 3
		private YunEdu.BLL.JC_GradeInfos bll_grade = new YunEdu.BLL.JC_GradeInfos();

		// Token: 0x04000004 RID: 4
		private YunEdu.BLL.JC_ClassInfos bll_class = new YunEdu.BLL.JC_ClassInfos();

		// Token: 0x04000005 RID: 5
		private YunEdu.BLL.Site_Dictionary bll_dict = new YunEdu.BLL.Site_Dictionary();

		// Token: 0x04000006 RID: 6
		private YunEdu.Model.JC_StudentInfos model_student = new YunEdu.Model.JC_StudentInfos();
	}
}
