# REGISTRO-DE-CALIFICACIONES-SALDIVAR

# Descripción del programa
Este programa permite registrar las calificaciones de los estudiantes y calcular sus resultados automáticamente, para cada estudiante se introduce su matrícula, nombre y tres notas, con las cuales se obtiene el promedio y se sabe si aprobó o reprobó, también incluye un resumen donde se muestra la cantidad de aprobados y reprobados, el promedio general del curso y el promedio más alto, y también el programa cuenta con validaciones para evitar errores al introducir los datos.

# Capturas del programa:

## Captura 1: Formulario inicial
<img width="397" height="248" alt="image" src="https://github.com/user-attachments/assets/1f3c58a1-8fa6-42c1-a490-7e05c3381b2a" />

En esta captura se muestra la pantalla principal del programa, donde podemos ingresar la matrícula, el nombre y las tres calificaciones del estudiante. También se encuentran los apartados que muestran el promedio, el estado del estudiante y los resultados generales del curso, junto con los botones que permiten registrar, limpiar, consultar el resumen y salir.

## Captura 2: Estudiante aprobado
<img width="400" height="246" alt="image" src="https://github.com/user-attachments/assets/9db2af40-c904-4602-8790-be8878d5c9b2" />

Aquí podemos observar el registro de un estudiante con sus tres calificaciones. Al presionar Registrar, el programa calcula automáticamente su promedio y, como es igual o superior a 70 puntos, lo identifica como aprobado. Además, actualiza el contador de aprobados y los resultados generales del curso.

## Captura 3: Estudiante reprobado
<img width="793" height="496" alt="image" src="https://github.com/user-attachments/assets/c1daecee-fe14-4dd9-b491-5a2d72e78299" />

En esta captura registramos un estudiante con calificaciones de un promedio inferior a 70 puntos, el programa lo identifica como reprobado, actualiza el contador de reprobados y toma en cuenta su promedio para los resultados generales del curso.

<img width="403" height="246" alt="image" src="https://github.com/user-attachments/assets/8e075d68-9aec-4635-91ba-b9345c1c64d9" />

El programa muestra esta advertencia para informar que el estudiante no alcanzó la calificación requerida que seria un promedio menor de 70, que es la nota mínima para aprobar

## Captura 4: Validación de datos
<img width="399" height="245" alt="image" src="https://github.com/user-attachments/assets/e7014c13-b8c2-4907-b08b-d9dc34364acb" />

Aquí podemos observar cómo el programa verifica la información antes de registrar un estudiante, básicamente cuando dejamos campos vacíos o introducimos calificaciones incorrectas, aparece un mensaje de error y el ErrorProvider señala los campos que debemos corregir, evitando que se registren datos inválidos.

## Captura 5: Resumen general
<img width="482" height="246" alt="image" src="https://github.com/user-attachments/assets/b1d330cc-2f76-4775-9882-241a92122e5e" />

En esta última captura se muestra el resumen después de registrar varios estudiantes, al presionar Resumen el programa presenta la cantidad de aprobados y reprobados, el promedio general del curso y el promedio más alto registrado, también cabe aclarar que los resultados se mantienen aunque utilicemos el botón Nuevo para registrar otro estudiante.
