"""
URL configuration for LethalTrackerApp project.

The `urlpatterns` list routes URLs to views. For more information please see:
    https://docs.djangoproject.com/en/5.1/topics/http/urls/
Examples:
Function views
    1. Add an import:  from my_app import views
    2. Add a URL to urlpatterns:  path('', views.home, name='home')
Class-based views
    1. Add an import:  from other_app.views import Home
    2. Add a URL to urlpatterns:  path('', Home.as_view(), name='home')
Including another URLconf
    1. Import the include() function: from django.urls import include, path
    2. Add a URL to urlpatterns:  path('blog/', include('blog.urls'))
"""
from django.contrib import admin
from django.urls import include, path
from . import views

urlpatterns = [
    path("admin/", admin.site.urls),
    path("goto/", views.helloWorld, name='goto'),
    path("api/submit/", views.saveMatchRecord, name='submit'),
    path("stats/", views.stats, name="stats"),
    path("", views.home, name='home'),
    path("players/", views.search_redirect, name="search_redirect"),
    path("players/<str:steamid>/", views.player_stats, name='player_stats'),
    path("matches/<str:roundid>/", views.match_stats, name ='match_stats'),
    path('auth/', include('social_django.urls', namespace='social')),
    path('login/', views.login, name="login"),
    path('logout/', views.logout, name="logout"),
    path("my_matches/", views.my_matches, name="my_matches"),
    path("privacypolicy/", views.privacy, name="privacy"),
    path("429/", views.fourtwonine, name="429"),
    path("toggle-crt/", views.toggle_crt, name="toggle_crt")   
]