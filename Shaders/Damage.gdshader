shader_type canvas_item;

void fragment() {
    float d = length(SCREEN_UV - vec2(0.5, 0.5));
    COLOR *= vec4(d, 0.0, 0.0, 0.4);
}