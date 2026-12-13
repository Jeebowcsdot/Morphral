shader_type canvas_item;

uniform vec3 c = vec3(0.361, 1, 1);
const float e = 2.718281828;
uniform float k: hint_range(0.0, 100.0); // 10-50

float exponentialEquation(float d) {
	float f = pow(e, k * (d - sqrt(0.5)));
	return f;
}

void fragment() {
	vec2 distanceVector = vec2(0.5, 0.5) - SCREEN_UV;
    float dist = sqrt( pow(distanceVector.x, 2) + pow(distanceVector.y, 2)); // vector length, but with cool math
    dist = sqrt(0.5) - dist; // invert

    COLOR = vec4(c, exponentialEquation(dist));
}