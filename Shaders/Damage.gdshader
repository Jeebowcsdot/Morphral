shader_type canvas_item;

uniform float lod: hint_range(0.0, 5.0) = 0.1;

void fragment() {
    float d = length(SCREEN_UV - vec2(0.5, 0.5));
    COLOR = vec4(d, 0.0, 0.0, 0.4); //* texture(SCREEN_TEXTURE, SCREEN_UV, lod);
}