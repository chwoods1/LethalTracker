from django.db import models

class MatchRecord(models.Model):

    steamID = models.CharField(max_length=100)
    stepsTaken = models.IntegerField()
    timeAlive = models.IntegerField()
    timesScanned = models.IntegerField()
    scrapUpTotal = models.IntegerField()
    scrapToShip = models.IntegerField()
    levelName = models.CharField(max_length=100)
    daysPlayed = models.IntegerField()
    quotasFinished = models.IntegerField()
    causeOfDeath = models.CharField(max_length=255)
    timeStamp = models.DateTimeField(auto_now_add=True)
    roundID = models.CharField(max_length=64)
    moonSeed = models.CharField(max_length=8)
    weather = models.CharField(max_length=16)

    def __str__(self):
        return f"Match #{self.id}: {self.steamID} @ {self.levelName} on {self.timeStamp}"
    
class SteamProfileCache(models.Model):
    steamID = models.CharField(max_length=100)
    nickname = models.CharField(max_length=32)
    profilePicSmall = models.URLField()
    profilePicMedium = models.URLField()
    profilePicLarge = models.URLField()
    lastUpdated = models.DateTimeField(auto_now=True)

    def __str__(self):
        return f"nickname {self.nickname}: {self.steamID} last updated {self.lastUpdated}"
    