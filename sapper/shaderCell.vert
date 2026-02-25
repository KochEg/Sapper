#version 330 core
layout (location = 0) in vec2 aPosition;  // позиция вершины
layout (location = 1) in vec3 aColor; // цвет вершины

uniform mat4 uTransform;
uniform vec2 uOffset;

out vec3 vColor;

void main()
{
    vec2 finalPos = aPosition + uOffset;
    gl_Position = uTransform * vec4(finalPos, 0.0, 1.0);
    vColor = aColor;
}