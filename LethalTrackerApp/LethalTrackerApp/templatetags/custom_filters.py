import os
from django.conf import settings
from django.templatetags.static import static
from django import template

register = template.Library()

@register.filter
def get_levelimg_or_default(level_name):
    """
    Returns the URL for the image if it exists in the static directory,
    otherwise returns the default image URL.
    """
    default_path = "/banners/default.png"

    if not level_name:  # If level_name is None or empty, use the default image
        return static(default_path)

    # Construct the full path to the expected image file
    image_path = f"banners/{level_name}.png"
    full_image_path = os.path.join(settings.STATICFILES_DIRS[0], image_path)
    # Check if the file exists and return the corresponding URL
    if os.path.exists(full_image_path):
        return static(image_path)
    
    # If the file doesn't exist, return the default image URL
    return static(default_path)

@register.filter
def get_weathericon(weather):
    default_path = "/icons/None.png"

    if not weather:  # If level_name is None or empty, use the default image
        return static(default_path)
    
    image_path = f"icons/{weather}.png"
    full_image_path = os.path.join(settings.STATICFILES_DIRS[0], image_path)

    if os.path.exists(full_image_path):
        return static(image_path)
    
    return static(default_path)

@register.filter
def get_deathicon(death):
    default_path = "/icons/None.png"
    image_path = "icons/dead.png"
    if (death=="None"):
        return static(default_path)
    
    return static(image_path)

@register.filter
def get_playerdeath(death):
    if death!="None":
        return death
    return ""