using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BitacoraDocente.Dominio.Migrations
{
    /// <inheritdoc />
    public partial class Creaciondetodaslastablas : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterDatabase()
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "areas_curriculares",
                columns: table => new
                {
                    area_curricular_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    nombre = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    descripcion = table.Column<string>(type: "varchar(1000)", maxLength: 1000, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_areas_curriculares", x => x.area_curricular_id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "estudiantes",
                columns: table => new
                {
                    estudiante_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    TipoDocumento = table.Column<int>(type: "int", nullable: false),
                    numero_documento = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    apellido_paterno = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    apellido_materno = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    nombre = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    fecha_nacimiento = table.Column<DateOnly>(type: "date", nullable: false),
                    genero = table.Column<int>(type: "int", nullable: false),
                    nombre_tutor = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    telefono_tutor = table.Column<string>(type: "varchar(15)", maxLength: 15, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    esta_activo = table.Column<bool>(type: "tinyint(1)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_estudiantes", x => x.estudiante_id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "competencias",
                columns: table => new
                {
                    competencia_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    area_curricular_id = table.Column<int>(type: "int", nullable: false),
                    nombre = table.Column<string>(type: "varchar(30)", maxLength: 30, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    descripcion = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    es_transversal = table.Column<bool>(type: "tinyint(1)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_competencias", x => x.competencia_id);
                    table.ForeignKey(
                        name: "FK_competencias_areas_curriculares_area_curricular_id",
                        column: x => x.area_curricular_id,
                        principalTable: "areas_curriculares",
                        principalColumn: "area_curricular_id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "planificaciones",
                columns: table => new
                {
                    planificacion_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    area_curricular_id = table.Column<int>(type: "int", nullable: false),
                    anio_escolar = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_planificaciones", x => x.planificacion_id);
                    table.ForeignKey(
                        name: "FK_planificaciones_areas_curriculares_area_curricular_id",
                        column: x => x.area_curricular_id,
                        principalTable: "areas_curriculares",
                        principalColumn: "area_curricular_id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "observaciones",
                columns: table => new
                {
                    observacion_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    estudiante_id = table.Column<int>(type: "int", nullable: false),
                    texto = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_observaciones", x => x.observacion_id);
                    table.ForeignKey(
                        name: "FK_observaciones_estudiantes_estudiante_id",
                        column: x => x.estudiante_id,
                        principalTable: "estudiantes",
                        principalColumn: "estudiante_id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "capacidades",
                columns: table => new
                {
                    capacidad_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    competencia_id = table.Column<int>(type: "int", nullable: false),
                    nombre = table.Column<string>(type: "varchar(30)", maxLength: 30, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    descripcion = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_capacidades", x => x.capacidad_id);
                    table.ForeignKey(
                        name: "FK_capacidades_competencias_competencia_id",
                        column: x => x.competencia_id,
                        principalTable: "competencias",
                        principalColumn: "competencia_id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "unidades_didacticas",
                columns: table => new
                {
                    unidad_didactica_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    planificacion_id = table.Column<int>(type: "int", nullable: false),
                    titulo = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_unidades_didacticas", x => x.unidad_didactica_id);
                    table.ForeignKey(
                        name: "FK_unidades_didacticas_planificaciones_planificacion_id",
                        column: x => x.planificacion_id,
                        principalTable: "planificaciones",
                        principalColumn: "planificacion_id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "sesiones",
                columns: table => new
                {
                    sesion_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    unidad_didactica_id = table.Column<int>(type: "int", nullable: false),
                    competencia_id = table.Column<int>(type: "int", nullable: false),
                    titulo = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    fecha = table.Column<DateOnly>(type: "date", nullable: false),
                    proposito = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_sesiones", x => x.sesion_id);
                    table.ForeignKey(
                        name: "FK_sesiones_unidades_didacticas_unidad_didactica_id",
                        column: x => x.unidad_didactica_id,
                        principalTable: "unidades_didacticas",
                        principalColumn: "unidad_didactica_id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "asistencias",
                columns: table => new
                {
                    asistencia_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    estudiante_id = table.Column<int>(type: "int", nullable: false),
                    sesion_id = table.Column<int>(type: "int", nullable: false),
                    estado = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_asistencias", x => x.asistencia_id);
                    table.ForeignKey(
                        name: "FK_asistencias_estudiantes_estudiante_id",
                        column: x => x.estudiante_id,
                        principalTable: "estudiantes",
                        principalColumn: "estudiante_id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_asistencias_sesiones_sesion_id",
                        column: x => x.sesion_id,
                        principalTable: "sesiones",
                        principalColumn: "sesion_id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "desempenios",
                columns: table => new
                {
                    desempenio_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    capacidad_id = table.Column<int>(type: "int", nullable: false),
                    estudiante_id = table.Column<int>(type: "int", nullable: false),
                    sesion_id = table.Column<int>(type: "int", nullable: false),
                    esta_logrado = table.Column<bool>(type: "tinyint(1)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_desempenios", x => x.desempenio_id);
                    table.ForeignKey(
                        name: "FK_desempenios_capacidades_capacidad_id",
                        column: x => x.capacidad_id,
                        principalTable: "capacidades",
                        principalColumn: "capacidad_id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_desempenios_estudiantes_estudiante_id",
                        column: x => x.estudiante_id,
                        principalTable: "estudiantes",
                        principalColumn: "estudiante_id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_desempenios_sesiones_sesion_id",
                        column: x => x.sesion_id,
                        principalTable: "sesiones",
                        principalColumn: "sesion_id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_AreaCurricular_Nombre",
                table: "areas_curriculares",
                column: "nombre");

            migrationBuilder.CreateIndex(
                name: "IX_Asistencias_EstudianteId",
                table: "asistencias",
                column: "estudiante_id");

            migrationBuilder.CreateIndex(
                name: "IX_asistencias_sesion_id",
                table: "asistencias",
                column: "sesion_id");

            migrationBuilder.CreateIndex(
                name: "IX_Capacidades_CompetenciaId",
                table: "capacidades",
                column: "competencia_id");

            migrationBuilder.CreateIndex(
                name: "IX_Competencias_AreaCurricularId",
                table: "competencias",
                column: "area_curricular_id");

            migrationBuilder.CreateIndex(
                name: "IX_desempenios_capacidad_id",
                table: "desempenios",
                column: "capacidad_id");

            migrationBuilder.CreateIndex(
                name: "IX_desempenios_sesion_id",
                table: "desempenios",
                column: "sesion_id");

            migrationBuilder.CreateIndex(
                name: "IX_Estudiante_Sesion",
                table: "desempenios",
                columns: new[] { "estudiante_id", "sesion_id" });

            migrationBuilder.CreateIndex(
                name: "IX_Estudiante_Tipo_NumeroDocumento",
                table: "estudiantes",
                columns: new[] { "TipoDocumento", "numero_documento" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Observaciones_EstudianteId",
                table: "observaciones",
                column: "estudiante_id");

            migrationBuilder.CreateIndex(
                name: "IX_Planificacion_AreaCurricular_AnioEscolar",
                table: "planificaciones",
                columns: new[] { "area_curricular_id", "anio_escolar" });

            migrationBuilder.CreateIndex(
                name: "IX_Sesiones_UnidadId",
                table: "sesiones",
                column: "unidad_didactica_id");

            migrationBuilder.CreateIndex(
                name: "IX_UnidadDidactica_PlanificacionId",
                table: "unidades_didacticas",
                column: "planificacion_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "asistencias");

            migrationBuilder.DropTable(
                name: "desempenios");

            migrationBuilder.DropTable(
                name: "observaciones");

            migrationBuilder.DropTable(
                name: "capacidades");

            migrationBuilder.DropTable(
                name: "sesiones");

            migrationBuilder.DropTable(
                name: "estudiantes");

            migrationBuilder.DropTable(
                name: "competencias");

            migrationBuilder.DropTable(
                name: "unidades_didacticas");

            migrationBuilder.DropTable(
                name: "planificaciones");

            migrationBuilder.DropTable(
                name: "areas_curriculares");
        }
    }
}
