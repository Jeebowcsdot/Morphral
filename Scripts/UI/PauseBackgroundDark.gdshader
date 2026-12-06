shader_type canvas_item;

uniform vec4 finalBgColor = vec4(0, 0, 0, 0);
uniform float darknessFactor: hint_range(0.0, 1.0) = 0.2;
uniform float t: hint_range(0.0, 0.55) = 0.0;

void fragment() {
	vec4 color = finalBgColor;
    color.a = min(1.2 * t, 0.65);
    color.a += darknessFactor * (0.5 - SCREEN_UV.x);
    COLOR = color;
}